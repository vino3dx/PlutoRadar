using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using OSC.NET;

namespace TUIO;

public class TuioClient
{
	private bool connected;

	private int port;

	private OSCReceiver receiver;

	private Thread thread;

	private object cursorSync;

	private object objectSync;

	private object blobSync;

	private Dictionary<long, TuioObject> objectList;

	private List<long> aliveObjectList;

	private List<long> newObjectList;

	private Dictionary<long, TuioCursor> cursorList;

	private List<long> aliveCursorList;

	private List<long> newCursorList;

	private Dictionary<long, TuioBlob> blobList;

	private List<long> aliveBlobList;

	private List<long> newBlobList;

	private List<TuioObject> frameObjects;

	private List<TuioCursor> frameCursors;

	private List<TuioBlob> frameBlobs;

	private List<TuioCursor> freeCursorList;

	private int maxCursorID;

	private List<TuioBlob> freeBlobList;

	private int maxBlobID;

	private int currentFrame;

	private TuioTime currentTime;

	private List<TuioListener> listenerList;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioClient()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioClient(int port)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int getPort()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void connect()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void disconnect()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool isConnected()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void listen()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void processMessage(OSCMessage message)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void addTuioListener(TuioListener listener)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void removeTuioListener(TuioListener listener)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void removeAllTuioListeners()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<TuioObject> getTuioObjects()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<TuioCursor> getTuioCursors()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<TuioBlob> getTuioBlobs()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioObject getTuioObject(long s_id)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioCursor getTuioCursor(long s_id)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioBlob getTuioBlob(long s_id)
	{
		throw new Exception("Runtime exception");
	}
}
