#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using UnityEngine.Scripting;

namespace ExitGames.Client.Photon
{
	// Created through Activator.CreateInstance, so code stripping can't see that it's used.
	// The browser raises the callbacks between frames, on the same thread as everything else.
	[Preserve]
	internal class SocketWebTcp : IPhotonSocket, IDisposable
	{
		private delegate void OpenCallback(int id);

		private delegate void MessageCallback(int id, IntPtr data, int length);

		private delegate void CloseCallback(int id, int code);

		private static readonly Dictionary<int, SocketWebTcp> sockets = new Dictionary<int, SocketWebTcp>();

		private int id;

		[DllImport("__Internal")]
		private static extern int PhotonSocketOpen(string url, string protocol, OpenCallback onOpen, MessageCallback onMessage, CloseCallback onClose);

		[DllImport("__Internal")]
		private static extern int PhotonSocketSend(int id, byte[] data, int length);

		[DllImport("__Internal")]
		private static extern void PhotonSocketClose(int id);

		[Preserve]
		public SocketWebTcp(PeerBase npeer)
			: base(npeer)
		{
			base.Protocol = npeer.usedProtocol;
			PollReceive = false;
		}

		public void Dispose()
		{
			Disconnect();
		}

		public override bool Connect()
		{
			if (!base.Connect())
			{
				return false;
			}
			base.State = PhotonSocketState.Connecting;
			id = PhotonSocketOpen(peerBase.ServerAddress, "GpBinaryV16", OnOpen, OnMessage, OnClose);
			sockets[id] = this;
			return true;
		}

		public override bool Disconnect()
		{
			base.State = PhotonSocketState.Disconnecting;
			if (sockets.Remove(id))
			{
				PhotonSocketClose(id);
			}
			base.State = PhotonSocketState.Disconnected;
			return true;
		}

		public override PhotonSocketError Send(byte[] data, int length)
		{
			if (base.State != PhotonSocketState.Connected || PhotonSocketSend(id, data, length) == 0)
			{
				return PhotonSocketError.Skipped;
			}
			return PhotonSocketError.Success;
		}

		public override PhotonSocketError Receive(out byte[] data)
		{
			data = null;
			return PhotonSocketError.NoData;
		}

		[MonoPInvokeCallback(typeof(OpenCallback))]
		private static void OnOpen(int id)
		{
			SocketWebTcp socket;
			if (sockets.TryGetValue(id, out socket))
			{
				socket.State = PhotonSocketState.Connected;
				socket.peerBase.OnConnect();
			}
		}

		[MonoPInvokeCallback(typeof(MessageCallback))]
		private static void OnMessage(int id, IntPtr data, int length)
		{
			SocketWebTcp socket;
			if (length > 0 && sockets.TryGetValue(id, out socket))
			{
				byte[] bytes = new byte[length];
				Marshal.Copy(data, bytes, 0, length);
				socket.HandleReceivedDatagram(bytes, length, false);
			}
		}

		[MonoPInvokeCallback(typeof(CloseCallback))]
		private static void OnClose(int id, int code)
		{
			SocketWebTcp socket;
			if (!sockets.TryGetValue(id, out socket))
			{
				return;
			}
			sockets.Remove(id);
			bool wasConnected = socket.State == PhotonSocketState.Connected;
			socket.EnqueueDebugReturn(DebugLevel.ERROR, "WebSocket to " + socket.peerBase.ServerAddress + " closed with code " + code);
			socket.HandleException(wasConnected ? StatusCode.DisconnectByServer : StatusCode.ExceptionOnConnect);
		}
	}
}
#endif
