var PhotonWebSocketLib = {
	$photonSockets: { nextId: 1, open: {} },

	// Returns an id. Callbacks always arrive later, never from inside this call.
	PhotonSocketOpen__deps: ["malloc", "free", "$UTF8ToString"],
	PhotonSocketOpen: function (urlPtr, protocolPtr, onOpen, onMessage, onClose) {
		var id = photonSockets.nextId++;
		var closed = function (event) {
			if (!photonSockets.open[id]) return;
			delete photonSockets.open[id];
			{{{ makeDynCall('vii', 'onClose') }}}(id, event ? event.code : 0);
		};
		try {
			var socket = new WebSocket(UTF8ToString(urlPtr), UTF8ToString(protocolPtr));
			socket.binaryType = "arraybuffer";
			photonSockets.open[id] = socket;
			socket.onopen = function () {
				if (photonSockets.open[id]) {{{ makeDynCall('vi', 'onOpen') }}}(id);
			};
			socket.onmessage = function (event) {
				if (!photonSockets.open[id] || !(event.data instanceof ArrayBuffer)) return;
				var bytes = new Uint8Array(event.data);
				var buffer = _malloc(bytes.length);
				HEAPU8.set(bytes, buffer);
				try {
					{{{ makeDynCall('viii', 'onMessage') }}}(id, buffer, bytes.length);
				} finally {
					_free(buffer);
				}
			};
			socket.onclose = closed;
		} catch (e) {
			console.error("PhotonSocketOpen: " + e);
			photonSockets.open[id] = {};
			setTimeout(closed, 0);
		}
		return id;
	},

	PhotonSocketSend: function (id, dataPtr, length) {
		var socket = photonSockets.open[id];
		if (!socket || socket.readyState !== 1) return 0;
		socket.send(HEAPU8.slice(dataPtr, dataPtr + length));
		return 1;
	},

	// The C# side asked for this one, so it gets no close callback.
	PhotonSocketClose: function (id) {
		var socket = photonSockets.open[id];
		delete photonSockets.open[id];
		if (socket && socket.close) socket.close();
	}
};
autoAddDeps(PhotonWebSocketLib, "$photonSockets");
mergeInto(LibraryManager.library, PhotonWebSocketLib);
