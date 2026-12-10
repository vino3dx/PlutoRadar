using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace OSC.NET;

public class OSCReceiver
{
	protected UdpClient udpClient;

	protected int localPort;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OSCReceiver(int localPort)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Connect()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Close()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OSCPacket Receive()
	{
		throw new Exception("Runtime exception");
	}
}
