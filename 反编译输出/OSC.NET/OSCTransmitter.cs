using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace OSC.NET;

public class OSCTransmitter
{
	protected UdpClient udpClient;

	protected string remoteHost;

	protected int remotePort;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OSCTransmitter(string remoteHost, int remotePort)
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
	public int Send(OSCPacket packet)
	{
		throw new Exception("Runtime exception");
	}
}
