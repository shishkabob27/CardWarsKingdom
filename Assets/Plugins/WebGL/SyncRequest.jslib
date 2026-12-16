mergeInto(LibraryManager.library, {
	// Blocking on purpose: async requests can't finish while C# waits on the browser's only thread.
	// shortcut: freezes the page until the file arrives, use only for small StreamingAssets files.
	SyncGetText__deps: ["malloc", "$UTF8ToString", "$lengthBytesUTF8", "$stringToUTF8"],
	SyncGetText: function (urlPtr) {
		var url = UTF8ToString(urlPtr);
		var text = "";
		try {
			var xhr = new XMLHttpRequest();
			xhr.open("GET", url, false);
			xhr.send();
			if (xhr.status === 200) text = xhr.responseText;
			else console.error("SyncGetText " + url + ": HTTP " + xhr.status);
		} catch (e) {
			console.error("SyncGetText " + url + ": " + e);
		}
		var size = lengthBytesUTF8(text) + 1;
		var buffer = _malloc(size);
		stringToUTF8(text, buffer, size);
		return buffer;
	}
});
