var TygaZenClipRecorder = {
  $TZR: {
    LEAD: 6,
    MIMES: ['video/mp4;codecs=avc1.42E01E,mp4a.40.2', 'video/mp4', 'video/webm;codecs=vp9,opus', 'video/webm;codecs=vp8,opus', 'video/webm'],
    on: false, slots: [], timers: [], holds: {}, jobs: {}, nextJob: 1, error: '',
    now: function () { return performance.now() / 1000; },
    fail: function (why) { TZR.error = String(why); try { console.warn('[Tygazen] clip recorder: ' + why); } catch (e) {} },
    pick: function (hasAudio) {
      for (var i = 0; i < TZR.MIMES.length; i++) {
        var m = TZR.MIMES[i];
        if (!hasAudio && m.indexOf('video/webm') === 0) m = m.replace(/,opus$/, '');
        if (MediaRecorder.isTypeSupported(m)) return m;
      }
      return null;
    },
    newSlot: function () {
      var slot = { chunks: [], startedAt: TZR.now(), held: false };
      var tracks = new MediaStream(TZR.stream.getTracks());
      slot.mime = TZR.pick(tracks.getAudioTracks().length > 0) || TZR.mime;
      try {
        slot.rec = new MediaRecorder(tracks, { mimeType: slot.mime, videoBitsPerSecond: TZR.bitrate });
      } catch (e) { TZR.fail('the browser refused the recorder: ' + e.message); return null; }
      slot.rec.ondataavailable = function (e) { if (e.data && e.data.size) slot.chunks.push(e.data); };
      slot.rec.onerror = function (e) { TZR.fail((e && e.error && e.error.message) || 'recorder error'); };
      slot.rec.start(1000);
      return slot;
    },
    discard: function (slot) {
      if (!slot) return;
      try { slot.rec.ondataavailable = null; slot.rec.onstop = null; if (slot.rec.state !== 'inactive') slot.rec.stop(); } catch (e) {}
      slot.chunks = [];
    },
    recycle: function () {
      var t = TZR.now();
      for (var i = 0; i < TZR.slots.length; i++) {
        var s = TZR.slots[i];
        if (s && !s.held && t - s.startedAt >= TZR.LEAD * 2) { TZR.discard(s); TZR.slots[i] = TZR.newSlot(); }
      }
    },
    replace: function (slot) {
      var i = TZR.slots.indexOf(slot);
      if (i >= 0) TZR.slots[i] = TZR.on ? TZR.newSlot() : null;
    },
    addAudio: function () {
      if (!TZR.tap || !TZR.stream || TZR.audioIn) return;
      TZR.tap.stream.getAudioTracks().forEach(function (t) { TZR.stream.addTrack(t); });
      TZR.audioIn = true;
    },
    restartIdle: function () {
      for (var i = 0; i < TZR.slots.length; i++) {
        var s = TZR.slots[i];
        if (s && !s.held) { TZR.discard(s); TZR.slots[i] = TZR.on ? TZR.newSlot() : null; }
      }
    },
    onHide: function () {
      if (document.visibilityState !== 'hidden') return;
      for (var i = 0; i < TZR.slots.length; i++) {
        var s = TZR.slots[i];
        if (s && !s.held) { TZR.discard(s); TZR.slots[i] = TZR.on ? TZR.newSlot() : null; }
      }
    },
    tapAudio: function () {
      if (typeof WEBAudio === 'undefined' || !WEBAudio.audioContext) return null;
      var ctx = WEBAudio.audioContext;
      var tap = ctx.createMediaStreamDestination();
      var connect = AudioNode.prototype.connect;
      TZR.connect = connect;
      AudioNode.prototype.connect = function (dest) {
        var r = connect.apply(this, arguments);
        if (dest === ctx.destination && TZR.on) { try { connect.call(this, tap); } catch (e) {} }
        return r;
      };
      return tap;
    },
    key: function (from) { return Number(from).toFixed(3); }
  },
  TZRec_Start__deps: ['$TZR'],
  TZRec_Start: function (fps, keepSeconds, bitrate) {
    if (TZR.on) return 1;
    TZR.error = '';
    if (typeof MediaRecorder === 'undefined') { TZR.fail('this browser has no MediaRecorder'); return 0; }
    TZR.mime = null;
    for (var i = 0; i < TZR.MIMES.length; i++) if (MediaRecorder.isTypeSupported(TZR.MIMES[i])) { TZR.mime = TZR.MIMES[i]; break; }
    if (!TZR.mime) { TZR.fail('this browser records neither MP4 nor WebM'); return 0; }
    var canvas = Module['canvas'];
    if (!canvas || typeof canvas.captureStream !== 'function') { TZR.fail('the game canvas cannot be captured'); return 0; }
    TZR.LEAD = Math.max(3, Math.min(keepSeconds || 6, 6));
    TZR.bitrate = bitrate > 0 ? bitrate : 2500000;
    try { TZR.stream = canvas.captureStream(fps > 0 ? fps : 30); }
    catch (e) { TZR.fail('the game canvas cannot be captured: ' + e.message); return 0; }
    TZR.audioIn = false;
    try {
      var tap = TZR.tapAudio();
      TZR.tap = tap;
      if (tap) {
        var ctx = WEBAudio.audioContext;
        if (ctx.state === 'running') TZR.addAudio();
        else {
          TZR.onAudio = function () { if (TZR.on && !TZR.audioIn && ctx.state === 'running') { TZR.addAudio(); TZR.restartIdle(); } };
          ctx.addEventListener('statechange', TZR.onAudio);
        }
      }
    } catch (e) { TZR.tap = null; }
    TZR.on = true;
    TZR.slots = [TZR.newSlot(), null];
    if (!TZR.slots[0]) { TZR.on = false; return 0; }
    TZR.timers.push(setTimeout(function () { if (TZR.on) TZR.slots[1] = TZR.newSlot(); }, TZR.LEAD * 1000));
    TZR.timers.push(setInterval(TZR.recycle, 250));
    document.addEventListener('visibilitychange', TZR.onHide);
    return 1;
  },
  TZRec_Stop__deps: ['$TZR'],
  TZRec_Stop: function () {
    TZR.on = false;
    TZR.timers.forEach(function (t) { clearTimeout(t); clearInterval(t); });
    TZR.timers = [];
    document.removeEventListener('visibilitychange', TZR.onHide);
    TZR.slots.forEach(function (s) { TZR.discard(s); });
    TZR.slots = [];
    TZR.holds = {};
    if (TZR.onAudio) { try { WEBAudio.audioContext.removeEventListener('statechange', TZR.onAudio); } catch (e) {} TZR.onAudio = null; }
    TZR.audioIn = false;
    if (TZR.connect) { AudioNode.prototype.connect = TZR.connect; TZR.connect = null; }
    if (TZR.stream) { try { TZR.stream.getTracks().forEach(function (t) { t.stop(); }); } catch (e) {} TZR.stream = null; }
  },
  TZRec_Now__deps: ['$TZR'],
  TZRec_Now: function () { return TZR.now(); },
  TZRec_Hold__deps: ['$TZR'],
  TZRec_Hold: function (from, until) {
    if (!TZR.on) return 0;
    var free = TZR.slots.filter(function (s) { return s && !s.held; });
    var reach = free.filter(function (s) { return s.startedAt <= from; }).sort(function (a, b) { return b.startedAt - a.startedAt; })[0];
    var slot = reach || free.sort(function (a, b) { return a.startedAt - b.startedAt; })[0];
    if (!slot) { TZR.fail('both recorders are busy with earlier moments'); return 0; }
    slot.held = true;
    TZR.holds[TZR.key(from)] = { slot: slot, from: from, until: until };
    return 1;
  },
  TZRec_Save__deps: ['$TZR'],
  TZRec_Save: function (start, duration, pathPtr) {
    var path = UTF8ToString(pathPtr);
    var hold = TZR.holds[TZR.key(start)];
    if (!hold) { TZR.fail('no recorder was kept for this moment'); return 0; }
    delete TZR.holds[TZR.key(start)];
    var id = TZR.nextJob++;
    var job = TZR.jobs[id] = { state: 0, trim: 0, type: 'video/mp4' };
    var slot = hold.slot;
    slot.rec.onstop = function () {
      var blob = new Blob(slot.chunks, { type: slot.rec.mimeType || slot.mime || TZR.mime });
      TZR.replace(slot);
      blob.arrayBuffer().then(function (buf) {
        var dir = path.substring(0, path.lastIndexOf('/'));
        try { if (dir) FS.mkdirTree(dir); } catch (e) {}
        FS.writeFile(path, new Uint8Array(buf));
        job.trim = Math.max(0, start - slot.startedAt);
        job.type = String(blob.type || TZR.mime).split(';')[0];
        job.state = buf.byteLength > 0 ? 1 : -1;
        if (job.state < 0) TZR.fail('the recording came out empty');
      }).catch(function (e) { TZR.fail('the recording could not be written: ' + e.message); job.state = -1; });
    };
    try { slot.rec.stop(); }
    catch (e) { TZR.replace(slot); TZR.fail(e.message); job.state = -1; }
    for (var k in TZR.jobs) if (k < id - 32) delete TZR.jobs[k];
    return id;
  },
  TZRec_Job__deps: ['$TZR'],
  TZRec_Job: function (id) { var j = TZR.jobs[id]; return j ? j.state : -1; },
  TZRec_TrimStart__deps: ['$TZR'],
  TZRec_TrimStart: function (id) { var j = TZR.jobs[id]; return j ? j.trim : 0; },
  TZRec_ContentType__deps: ['$TZR'],
  TZRec_ContentType: function (id) {
    var j = TZR.jobs[id], s = j ? j.type : 'video/mp4';
    var n = lengthBytesUTF8(s) + 1, p = _malloc(n);
    stringToUTF8(s, p, n);
    return p;
  },
  TZRec_Error__deps: ['$TZR'],
  TZRec_Error: function () {
    var s = TZR.error || '', n = lengthBytesUTF8(s) + 1, p = _malloc(n);
    stringToUTF8(s, p, n);
    return p;
  }
};
autoAddDeps(TygaZenClipRecorder, '$TZR');
mergeInto(LibraryManager.library, TygaZenClipRecorder);
