"""Use the application's authorized OAuth only for YouTube TV API requests."""
import os
import unicodedata

from yt_dlp.extractor.youtube import YoutubeIE
from yt_dlp.extractor.youtube import YoutubeTabIE
from yt_dlp.utils import ExtractorError


class _YoutubeNativeAccountIE(YoutubeIE, plugin_name='native_account'):
    def _extract_player_responses(self, *args, **kwargs):
        result = super()._extract_player_responses(*args, **kwargs)
        self._infinity_links = []
        # YoutubeIE passes (clients, video_id, webpage_url) in supported
        # yt-dlp versions. Keep a defensive fallback for minor signature changes.
        video_id = kwargs.get('video_id')
        if not video_id and len(args) > 1 and isinstance(args[1], str):
            video_id = args[1]
        # Reuse responses already obtained for playback: no additional requests.
        def maps(value):
            if isinstance(value, dict):
                yield value
                for child in value.values():
                    yield from maps(child)
            elif isinstance(value, list):
                for child in value:
                    yield from maps(child)
        def text(value):
            if not isinstance(value, dict):
                return ''
            return value.get('simpleText') or ''.join(r.get('text', '') for r in value.get('runs', []))
        try:
            for response in result[0]:
                # Use only the main video's response; recursive traversal below
                # is for optional cards and can include unrelated/ad renderers.
                tracking = response.get('playbackTracking') if isinstance(response, dict) else None
                details = response.get('videoDetails', {}) if isinstance(response, dict) else {}
                if isinstance(details, dict) and details.get('videoId') not in (None, video_id):
                    tracking = None
                if isinstance(tracking, dict):
                    response_context = response.get('responseContext', {})
                    visitor_data = response_context.get('visitorData') if isinstance(response_context, dict) else None
                    if isinstance(visitor_data, str) and visitor_data:
                        self._infinity_playback_visitor_data = visitor_data
                    playback = tracking.get('videostatsPlaybackUrl', {})
                    watchtime = tracking.get('videostatsWatchtimeUrl', {})
                    playback_url = playback.get('baseUrl') if isinstance(playback, dict) else None
                    watchtime_url = watchtime.get('baseUrl') if isinstance(watchtime, dict) else None
                    if playback_url:
                        self._infinity_playback_tracking = playback_url
                    if watchtime_url:
                        self._infinity_playback_watchtime = watchtime_url
                for node in maps(response):
                    element = node.get('endscreenElementRenderer')
                    if element:
                        endpoint = element.get('endpoint', {}).get('watchEndpoint', {})
                        video = endpoint.get('videoId')
                        if video:
                            self._infinity_links.append(dict(videoId=video, title=text(element.get('title')),
                                start=float(element.get('startMs', 0))/1000,
                                end=float(element.get('endMs', 0))/1000,
                                left=float(element.get('left', .65)), top=float(element.get('top', .1)),
                                width=float(element.get('width', .28)), endscreen=True))
                    card = node.get('cardRenderer')
                    if card:
                        content = card.get('content', {}).get('videoInfoCardContentRenderer', {})
                        video = content.get('action', content.get('endpoint', {})).get('watchEndpoint', {}).get('videoId')
                        if video:
                            for cue in card.get('cueRanges', []):
                                start = float(cue.get('startCardActiveMs', 0))/1000
                                self._infinity_links.append(dict(videoId=video, title=text(content.get('videoTitle')),
                                    start=start, end=start+max(4, min(12, float(cue.get('teaserDurationMs', 5000))/1000)),
                                    left=.62, top=.04, width=.34, endscreen=False))
        except (TypeError, ValueError, AttributeError):
            # Optional annotations must never prevent playback.
            self._infinity_links = []
        return result

    def _real_extract(self, url):
        self._infinity_links = []
        self._infinity_playback_tracking = None
        self._infinity_playback_watchtime = None
        self._infinity_playback_visitor_data = None
        result = super()._real_extract(url)
        if isinstance(result, dict):
            result['infinity_creator_links'] = self._infinity_links
            # Reuse the successful player response already fetched for playback.
            # This lets account history use the same tracking data as SmartTube,
            # without making a second /player request.
            if self._infinity_playback_tracking:
                result['infinity_playback_tracking'] = self._infinity_playback_tracking
            if self._infinity_playback_watchtime:
                result['infinity_playback_watchtime'] = self._infinity_playback_watchtime
            if self._infinity_playback_visitor_data:
                result['infinity_playback_visitor_data'] = self._infinity_playback_visitor_data
        return result

    @property
    def is_authenticated(self):
        return bool(os.environ.get('YOUTUBE_NATIVE_ACCESS_TOKEN')) or super().is_authenticated

    def generate_api_headers(self, *args, **kwargs):
        headers = super().generate_api_headers(*args, **kwargs)
        token = os.environ.get('YOUTUBE_NATIVE_ACCESS_TOKEN')
        if token and kwargs.get('default_client', 'web').startswith('tv'):
            headers['Authorization'] = f'Bearer {token}'
            headers['X-Youtube-Bootstrap-Logged-In'] = 'true'
        return headers


class _YoutubeInfinitySortingIE(YoutubeTabIE, plugin_name='infinity_sorting'):
    """Follow the channel's actual sorting command, rather than legacy URL flags."""

    @staticmethod
    def _infinity_maps(value):
        if isinstance(value, dict):
            yield value
            for child in value.values():
                yield from _YoutubeInfinitySortingIE._infinity_maps(child)
        elif isinstance(value, list):
            for child in value:
                yield from _YoutubeInfinitySortingIE._infinity_maps(child)

    def _extract_data(self, url, item_id, *args, **kwargs):
        data, ytcfg = super()._extract_data(url, item_id, *args, **kwargs)
        if self._configuration_arg('infinity_sort', ie_key=YoutubeTabIE.ie_key()) != ['popular']:
            return data, ytcfg
        tab = self._extract_selected_tab(self._extract_tab_renderers(data), fatal=False)
        if not tab:
            raise ExtractorError('Channel sorting is unavailable', expected=True)
        chip = None
        for node in self._infinity_maps(data):
            renderer = node.get('chipCloudChipRenderer') or node.get('chipViewModel')
            if not renderer:
                continue
            label = self._get_text(renderer, 'text') or renderer.get('text', '')
            if not isinstance(label, str):
                continue
            label = ''.join(c for c in unicodedata.normalize('NFKD', label.lower()) if not unicodedata.combining(c))
            if label in ('popular', 'populares', 'most popular', 'mais populares'):
                chip = renderer
                break
        if not chip:
            raise ExtractorError('The channel did not provide its popular sorting command', expected=True)
        if chip.get('isSelected') or chip.get('selected'):
            return data, ytcfg
        query = None
        for command in self._infinity_maps(chip):
            continuation = command.get('continuationCommand')
            browse = command.get('browseEndpoint')
            if continuation and continuation.get('token'):
                query = {'continuation': continuation['token']}
                break
            if browse and browse.get('browseId'):
                query = {key: browse[key] for key in ('browseId', 'params') if key in browse}
        if not query:
            raise ExtractorError('Invalid channel sorting command', expected=True)
        response = self._extract_response(
            item_id=item_id, query=query, ytcfg=ytcfg,
            headers=self.generate_api_headers(ytcfg=ytcfg, visitor_data=self._extract_visitor_data(data, ytcfg)),
            check_get_keys=('contents', 'onResponseReceivedActions', 'onResponseReceivedCommands', 'continuationContents'),
            note='Loading popular channel videos')
        sorted_tab = self._extract_selected_tab(self._extract_tab_renderers(response), fatal=False)
        if sorted_tab and sorted_tab.get('content'):
            tab['content'] = sorted_tab['content']
            return data, ytcfg
        candidates = []
        for command in self._infinity_maps(response):
            for name in ('reloadContinuationItemsCommand', 'appendContinuationItemsAction'):
                if name in command and isinstance(command[name].get('continuationItems'), list):
                    candidates.append(command[name]['continuationItems'])
            if 'richGridContinuation' in command:
                candidates.append(command['richGridContinuation'].get('contents') or [])
        def video_count(items):
            return sum(1 for node in self._infinity_maps(items) if any(
                key in node for key in ('videoRenderer', 'reelItemRenderer', 'lockupViewModel', 'shortsLockupViewModel')))
        items = max(candidates, key=video_count, default=None)
        if items is None:
            raise ExtractorError('No popular channel listing was returned', expected=True)
        tab['content'] = {'richGridRenderer': {'contents': items}}
        return data, ytcfg
