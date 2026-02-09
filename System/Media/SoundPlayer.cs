using System;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Threading;

namespace System.Media
{
	// Token: 0x020003A3 RID: 931
	[ToolboxItem(false)]
	[HostProtection(SecurityAction.LinkDemand, UI = true)]
	[Serializable]
	public class SoundPlayer : Component, ISerializable
	{
		// Token: 0x060022A1 RID: 8865 RVA: 0x000A4AFB File Offset: 0x000A2CFB
		public SoundPlayer()
		{
			this.loadAsyncOperationCompleted = new SendOrPostCallback(this.LoadAsyncOperationCompleted);
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x000A4B37 File Offset: 0x000A2D37
		public SoundPlayer(string soundLocation) : this()
		{
			if (soundLocation == null)
			{
				soundLocation = string.Empty;
			}
			this.SetupSoundLocation(soundLocation);
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x000A4B50 File Offset: 0x000A2D50
		public SoundPlayer(Stream stream) : this()
		{
			this.stream = stream;
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x000A4B60 File Offset: 0x000A2D60
		protected SoundPlayer(SerializationInfo serializationInfo, StreamingContext context)
		{
			foreach (SerializationEntry serializationEntry in serializationInfo)
			{
				string name = serializationEntry.Name;
				if (!(name == "SoundLocation"))
				{
					if (!(name == "Stream"))
					{
						if (name == "LoadTimeout")
						{
							this.LoadTimeout = (int)serializationEntry.Value;
						}
					}
					else
					{
						this.stream = (Stream)serializationEntry.Value;
						if (this.stream.CanSeek)
						{
							this.stream.Seek(0L, SeekOrigin.Begin);
						}
					}
				}
				else
				{
					this.SetupSoundLocation((string)serializationEntry.Value);
				}
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x060022A5 RID: 8869 RVA: 0x000A4C3A File Offset: 0x000A2E3A
		// (set) Token: 0x060022A6 RID: 8870 RVA: 0x000A4C42 File Offset: 0x000A2E42
		public int LoadTimeout
		{
			get
			{
				return this.loadTimeout;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("LoadTimeout", value, SR.GetString("SoundAPILoadTimeout"));
				}
				this.loadTimeout = value;
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x060022A7 RID: 8871 RVA: 0x000A4C6C File Offset: 0x000A2E6C
		// (set) Token: 0x060022A8 RID: 8872 RVA: 0x000A4CAE File Offset: 0x000A2EAE
		public string SoundLocation
		{
			get
			{
				if (this.uri != null && this.uri.IsFile)
				{
					new FileIOPermission(PermissionState.None)
					{
						AllFiles = FileIOPermissionAccess.PathDiscovery
					}.Demand();
				}
				return this.soundLocation;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (this.soundLocation.Equals(value))
				{
					return;
				}
				this.SetupSoundLocation(value);
				this.OnSoundLocationChanged(EventArgs.Empty);
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x060022A9 RID: 8873 RVA: 0x000A4CDB File Offset: 0x000A2EDB
		// (set) Token: 0x060022AA RID: 8874 RVA: 0x000A4CF3 File Offset: 0x000A2EF3
		public Stream Stream
		{
			get
			{
				if (this.uri != null)
				{
					return null;
				}
				return this.stream;
			}
			set
			{
				if (this.stream == value)
				{
					return;
				}
				this.SetupStream(value);
				this.OnStreamChanged(EventArgs.Empty);
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x060022AB RID: 8875 RVA: 0x000A4D11 File Offset: 0x000A2F11
		public bool IsLoadCompleted
		{
			get
			{
				return this.isLoadCompleted;
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x060022AC RID: 8876 RVA: 0x000A4D19 File Offset: 0x000A2F19
		// (set) Token: 0x060022AD RID: 8877 RVA: 0x000A4D21 File Offset: 0x000A2F21
		public object Tag
		{
			get
			{
				return this.tag;
			}
			set
			{
				this.tag = value;
			}
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x000A4D2C File Offset: 0x000A2F2C
		public void LoadAsync()
		{
			if (this.uri != null && this.uri.IsFile)
			{
				this.isLoadCompleted = true;
				FileInfo fileInfo = new FileInfo(this.uri.LocalPath);
				if (!fileInfo.Exists)
				{
					throw new FileNotFoundException(SR.GetString("SoundAPIFileDoesNotExist"), this.soundLocation);
				}
				this.OnLoadCompleted(new AsyncCompletedEventArgs(null, false, null));
				return;
			}
			else
			{
				if (this.copyThread != null && this.copyThread.ThreadState == ThreadState.Running)
				{
					return;
				}
				this.isLoadCompleted = false;
				this.streamData = null;
				this.currentPos = 0;
				this.asyncOperation = AsyncOperationManager.CreateOperation(null);
				this.LoadStream(false);
				return;
			}
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x000A4DD7 File Offset: 0x000A2FD7
		private void LoadAsyncOperationCompleted(object arg)
		{
			this.OnLoadCompleted((AsyncCompletedEventArgs)arg);
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x000A4DE5 File Offset: 0x000A2FE5
		private void CleanupStreamData()
		{
			this.currentPos = 0;
			this.streamData = null;
			this.isLoadCompleted = false;
			this.lastLoadException = null;
			this.doesLoadAppearSynchronous = false;
			this.copyThread = null;
			this.semaphore.Set();
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x000A4E20 File Offset: 0x000A3020
		public void Load()
		{
			if (!(this.uri != null) || !this.uri.IsFile)
			{
				this.LoadSync();
				return;
			}
			FileInfo fileInfo = new FileInfo(this.uri.LocalPath);
			if (!fileInfo.Exists)
			{
				throw new FileNotFoundException(SR.GetString("SoundAPIFileDoesNotExist"), this.soundLocation);
			}
			this.isLoadCompleted = true;
			this.OnLoadCompleted(new AsyncCompletedEventArgs(null, false, null));
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x000A4E94 File Offset: 0x000A3094
		private void LoadAndPlay(int flags)
		{
			if (string.IsNullOrEmpty(this.soundLocation) && this.stream == null)
			{
				SystemSounds.Beep.Play();
				return;
			}
			if (this.uri != null && this.uri.IsFile)
			{
				string localPath = this.uri.LocalPath;
				FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.Read, localPath);
				fileIOPermission.Demand();
				this.isLoadCompleted = true;
				SoundPlayer.IntSecurity.SafeSubWindows.Demand();
				System.ComponentModel.IntSecurity.UnmanagedCode.Assert();
				try
				{
					this.ValidateSoundFile(localPath);
					SoundPlayer.UnsafeNativeMethods.PlaySound(localPath, IntPtr.Zero, 2 | flags);
					return;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			this.LoadSync();
			SoundPlayer.ValidateSoundData(this.streamData);
			SoundPlayer.IntSecurity.SafeSubWindows.Demand();
			System.ComponentModel.IntSecurity.UnmanagedCode.Assert();
			try
			{
				SoundPlayer.UnsafeNativeMethods.PlaySound(this.streamData, IntPtr.Zero, 6 | flags);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x000A4F8C File Offset: 0x000A318C
		private void LoadSync()
		{
			if (!this.semaphore.WaitOne(this.LoadTimeout, false))
			{
				if (this.copyThread != null)
				{
					this.copyThread.Abort();
				}
				this.CleanupStreamData();
				throw new TimeoutException(SR.GetString("SoundAPILoadTimedOut"));
			}
			if (this.streamData != null)
			{
				return;
			}
			if (this.uri != null && !this.uri.IsFile && this.stream == null)
			{
				WebPermission webPermission = new WebPermission(NetworkAccess.Connect, this.uri.AbsolutePath);
				webPermission.Demand();
				WebRequest webRequest = WebRequest.Create(this.uri);
				webRequest.Timeout = this.LoadTimeout;
				WebResponse response = webRequest.GetResponse();
				this.stream = response.GetResponseStream();
			}
			if (this.stream.CanSeek)
			{
				this.LoadStream(true);
			}
			else
			{
				this.doesLoadAppearSynchronous = true;
				this.LoadStream(false);
				if (!this.semaphore.WaitOne(this.LoadTimeout, false))
				{
					if (this.copyThread != null)
					{
						this.copyThread.Abort();
					}
					this.CleanupStreamData();
					throw new TimeoutException(SR.GetString("SoundAPILoadTimedOut"));
				}
				this.doesLoadAppearSynchronous = false;
				if (this.lastLoadException != null)
				{
					throw this.lastLoadException;
				}
			}
			this.copyThread = null;
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x000A50C4 File Offset: 0x000A32C4
		private void LoadStream(bool loadSync)
		{
			if (loadSync && this.stream.CanSeek)
			{
				int num = (int)this.stream.Length;
				this.currentPos = 0;
				this.streamData = new byte[num];
				this.stream.Read(this.streamData, 0, num);
				this.isLoadCompleted = true;
				this.OnLoadCompleted(new AsyncCompletedEventArgs(null, false, null));
				return;
			}
			this.semaphore.Reset();
			this.copyThread = new Thread(new ThreadStart(this.WorkerThread));
			this.copyThread.Start();
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x000A5159 File Offset: 0x000A3359
		public void Play()
		{
			this.LoadAndPlay(1);
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x000A5162 File Offset: 0x000A3362
		public void PlaySync()
		{
			this.LoadAndPlay(0);
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x000A516B File Offset: 0x000A336B
		public void PlayLooping()
		{
			this.LoadAndPlay(9);
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x000A5178 File Offset: 0x000A3378
		private static Uri ResolveUri(string partialUri)
		{
			Uri uri = null;
			try
			{
				uri = new Uri(partialUri);
			}
			catch (UriFormatException)
			{
			}
			if (uri == null)
			{
				try
				{
					uri = new Uri(Path.GetFullPath(partialUri));
				}
				catch (UriFormatException)
				{
				}
			}
			return uri;
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x000A51CC File Offset: 0x000A33CC
		private void SetupSoundLocation(string soundLocation)
		{
			if (this.copyThread != null)
			{
				this.copyThread.Abort();
				this.CleanupStreamData();
			}
			this.uri = SoundPlayer.ResolveUri(soundLocation);
			this.soundLocation = soundLocation;
			this.stream = null;
			if (this.uri == null)
			{
				if (!string.IsNullOrEmpty(soundLocation))
				{
					throw new UriFormatException(SR.GetString("SoundAPIBadSoundLocation"));
				}
			}
			else if (!this.uri.IsFile)
			{
				this.streamData = null;
				this.currentPos = 0;
				this.isLoadCompleted = false;
			}
		}

		// Token: 0x060022BA RID: 8890 RVA: 0x000A5254 File Offset: 0x000A3454
		private void SetupStream(Stream stream)
		{
			if (this.copyThread != null)
			{
				this.copyThread.Abort();
				this.CleanupStreamData();
			}
			this.stream = stream;
			this.soundLocation = string.Empty;
			this.streamData = null;
			this.currentPos = 0;
			this.isLoadCompleted = false;
			if (stream != null)
			{
				this.uri = null;
			}
		}

		// Token: 0x060022BB RID: 8891 RVA: 0x000A52AB File Offset: 0x000A34AB
		public void Stop()
		{
			SoundPlayer.IntSecurity.SafeSubWindows.Demand();
			SoundPlayer.UnsafeNativeMethods.PlaySound(null, IntPtr.Zero, 64);
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060022BC RID: 8892 RVA: 0x000A52C5 File Offset: 0x000A34C5
		// (remove) Token: 0x060022BD RID: 8893 RVA: 0x000A52D8 File Offset: 0x000A34D8
		public event AsyncCompletedEventHandler LoadCompleted
		{
			add
			{
				base.Events.AddHandler(SoundPlayer.EventLoadCompleted, value);
			}
			remove
			{
				base.Events.RemoveHandler(SoundPlayer.EventLoadCompleted, value);
			}
		}

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060022BE RID: 8894 RVA: 0x000A52EB File Offset: 0x000A34EB
		// (remove) Token: 0x060022BF RID: 8895 RVA: 0x000A52FE File Offset: 0x000A34FE
		public event EventHandler SoundLocationChanged
		{
			add
			{
				base.Events.AddHandler(SoundPlayer.EventSoundLocationChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(SoundPlayer.EventSoundLocationChanged, value);
			}
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060022C0 RID: 8896 RVA: 0x000A5311 File Offset: 0x000A3511
		// (remove) Token: 0x060022C1 RID: 8897 RVA: 0x000A5324 File Offset: 0x000A3524
		public event EventHandler StreamChanged
		{
			add
			{
				base.Events.AddHandler(SoundPlayer.EventStreamChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(SoundPlayer.EventStreamChanged, value);
			}
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x000A5338 File Offset: 0x000A3538
		protected virtual void OnLoadCompleted(AsyncCompletedEventArgs e)
		{
			AsyncCompletedEventHandler asyncCompletedEventHandler = (AsyncCompletedEventHandler)base.Events[SoundPlayer.EventLoadCompleted];
			if (asyncCompletedEventHandler != null)
			{
				asyncCompletedEventHandler(this, e);
			}
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x000A5368 File Offset: 0x000A3568
		protected virtual void OnSoundLocationChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[SoundPlayer.EventSoundLocationChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x000A5398 File Offset: 0x000A3598
		protected virtual void OnStreamChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[SoundPlayer.EventStreamChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x000A53C8 File Offset: 0x000A35C8
		private void WorkerThread()
		{
			try
			{
				if (this.uri != null && !this.uri.IsFile && this.stream == null)
				{
					WebRequest webRequest = WebRequest.Create(this.uri);
					WebResponse response = webRequest.GetResponse();
					this.stream = response.GetResponseStream();
				}
				this.streamData = new byte[1024];
				int i = this.stream.Read(this.streamData, this.currentPos, 1024);
				int num = i;
				while (i > 0)
				{
					this.currentPos += i;
					if (this.streamData.Length < this.currentPos + 1024)
					{
						byte[] destinationArray = new byte[this.streamData.Length * 2];
						Array.Copy(this.streamData, destinationArray, this.streamData.Length);
						this.streamData = destinationArray;
					}
					i = this.stream.Read(this.streamData, this.currentPos, 1024);
					num += i;
				}
				this.lastLoadException = null;
			}
			catch (Exception ex)
			{
				this.lastLoadException = ex;
			}
			if (!this.doesLoadAppearSynchronous)
			{
				this.asyncOperation.PostOperationCompleted(this.loadAsyncOperationCompleted, new AsyncCompletedEventArgs(this.lastLoadException, false, null));
			}
			this.isLoadCompleted = true;
			this.semaphore.Set();
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x000A5520 File Offset: 0x000A3720
		private unsafe void ValidateSoundFile(string fileName)
		{
			SoundPlayer.NativeMethods.MMCKINFO mmckinfo = new SoundPlayer.NativeMethods.MMCKINFO();
			SoundPlayer.NativeMethods.MMCKINFO mmckinfo2 = new SoundPlayer.NativeMethods.MMCKINFO();
			SoundPlayer.NativeMethods.WAVEFORMATEX waveformatex = null;
			IntPtr intPtr = SoundPlayer.UnsafeNativeMethods.mmioOpen(fileName, IntPtr.Zero, 65536);
			if (intPtr == IntPtr.Zero)
			{
				throw new FileNotFoundException(SR.GetString("SoundAPIFileDoesNotExist"), this.soundLocation);
			}
			try
			{
				mmckinfo.fccType = SoundPlayer.mmioFOURCC('W', 'A', 'V', 'E');
				if (SoundPlayer.UnsafeNativeMethods.mmioDescend(intPtr, mmckinfo, null, 32) != 0)
				{
					throw new InvalidOperationException(SR.GetString("SoundAPIInvalidWaveFile", new object[]
					{
						this.soundLocation
					}));
				}
				while (SoundPlayer.UnsafeNativeMethods.mmioDescend(intPtr, mmckinfo2, mmckinfo, 0) == 0)
				{
					if (mmckinfo2.dwDataOffset + mmckinfo2.cksize > mmckinfo.dwDataOffset + mmckinfo.cksize)
					{
						throw new InvalidOperationException(SR.GetString("SoundAPIInvalidWaveHeader"));
					}
					if (mmckinfo2.ckID == SoundPlayer.mmioFOURCC('f', 'm', 't', ' ') && waveformatex == null)
					{
						int num = mmckinfo2.cksize;
						if (num < Marshal.SizeOf(typeof(SoundPlayer.NativeMethods.WAVEFORMATEX)))
						{
							num = Marshal.SizeOf(typeof(SoundPlayer.NativeMethods.WAVEFORMATEX));
						}
						waveformatex = new SoundPlayer.NativeMethods.WAVEFORMATEX();
						byte[] array = new byte[num];
						if (SoundPlayer.UnsafeNativeMethods.mmioRead(intPtr, array, num) != num)
						{
							throw new InvalidOperationException(SR.GetString("SoundAPIReadError", new object[]
							{
								this.soundLocation
							}));
						}
						try
						{
							fixed (byte* ptr = array)
							{
								Marshal.PtrToStructure((IntPtr)((void*)ptr), waveformatex);
							}
						}
						finally
						{
							byte* ptr = null;
						}
					}
					SoundPlayer.UnsafeNativeMethods.mmioAscend(intPtr, mmckinfo2, 0);
				}
				if (waveformatex == null)
				{
					throw new InvalidOperationException(SR.GetString("SoundAPIInvalidWaveHeader"));
				}
				if (waveformatex.wFormatTag != 1 && waveformatex.wFormatTag != 2 && waveformatex.wFormatTag != 3)
				{
					throw new InvalidOperationException(SR.GetString("SoundAPIFormatNotSupported"));
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					SoundPlayer.UnsafeNativeMethods.mmioClose(intPtr, 0);
				}
			}
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x000A573C File Offset: 0x000A393C
		private static void ValidateSoundData(byte[] data)
		{
			short num = -1;
			bool flag = false;
			if (data.Length < 12)
			{
				throw new InvalidOperationException(SR.GetString("SoundAPIInvalidWaveHeader"));
			}
			if (data[0] != 82 || data[1] != 73 || data[2] != 70 || data[3] != 70)
			{
				throw new InvalidOperationException(SR.GetString("SoundAPIInvalidWaveHeader"));
			}
			if (data[8] != 87 || data[9] != 65 || data[10] != 86 || data[11] != 69)
			{
				throw new InvalidOperationException(SR.GetString("SoundAPIInvalidWaveHeader"));
			}
			int num2 = 12;
			int num3 = data.Length;
			while (!flag && num2 < num3 - 8)
			{
				if (data[num2] == 102 && data[num2 + 1] == 109 && data[num2 + 2] == 116 && data[num2 + 3] == 32)
				{
					flag = true;
					int num4 = SoundPlayer.BytesToInt(data[num2 + 7], data[num2 + 6], data[num2 + 5], data[num2 + 4]);
					int num5 = 16;
					if (num4 != num5)
					{
						int num6 = 18;
						if (num3 < num2 + 8 + num6 - 1)
						{
							throw new InvalidOperationException(SR.GetString("SoundAPIInvalidWaveHeader"));
						}
						short num7 = SoundPlayer.BytesToInt16(data[num2 + 8 + num6 - 1], data[num2 + 8 + num6 - 2]);
						if ((int)num7 + num6 != num4)
						{
							throw new InvalidOperationException(SR.GetString("SoundAPIInvalidWaveHeader"));
						}
					}
					if (num3 < num2 + 9)
					{
						throw new InvalidOperationException(SR.GetString("SoundAPIInvalidWaveHeader"));
					}
					num = SoundPlayer.BytesToInt16(data[num2 + 9], data[num2 + 8]);
					num2 += num4 + 8;
				}
				else
				{
					num2 += 8 + SoundPlayer.BytesToInt(data[num2 + 7], data[num2 + 6], data[num2 + 5], data[num2 + 4]);
				}
			}
			if (!flag)
			{
				throw new InvalidOperationException(SR.GetString("SoundAPIInvalidWaveHeader"));
			}
			if (num != 1 && num != 2 && num != 3)
			{
				throw new InvalidOperationException(SR.GetString("SoundAPIFormatNotSupported"));
			}
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x000A5900 File Offset: 0x000A3B00
		private static short BytesToInt16(byte ch0, byte ch1)
		{
			int num = (int)ch1 | (int)ch0 << 8;
			return (short)num;
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x000A5917 File Offset: 0x000A3B17
		private static int BytesToInt(byte ch0, byte ch1, byte ch2, byte ch3)
		{
			return SoundPlayer.mmioFOURCC((char)ch3, (char)ch2, (char)ch1, (char)ch0);
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x000A5924 File Offset: 0x000A3B24
		private static int mmioFOURCC(char ch0, char ch1, char ch2, char ch3)
		{
			int num = 0;
			num |= (int)ch0;
			num |= (int)((int)ch1 << 8);
			num |= (int)((int)ch2 << 16);
			return num | (int)((int)ch3 << 24);
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x000A594C File Offset: 0x000A3B4C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (!string.IsNullOrEmpty(this.soundLocation))
			{
				info.AddValue("SoundLocation", this.soundLocation);
			}
			if (this.stream != null)
			{
				info.AddValue("Stream", this.stream);
			}
			info.AddValue("LoadTimeout", this.loadTimeout);
		}

		// Token: 0x04001F80 RID: 8064
		private const int blockSize = 1024;

		// Token: 0x04001F81 RID: 8065
		private const int defaultLoadTimeout = 10000;

		// Token: 0x04001F82 RID: 8066
		private Uri uri;

		// Token: 0x04001F83 RID: 8067
		private string soundLocation = string.Empty;

		// Token: 0x04001F84 RID: 8068
		private int loadTimeout = 10000;

		// Token: 0x04001F85 RID: 8069
		private object tag;

		// Token: 0x04001F86 RID: 8070
		private ManualResetEvent semaphore = new ManualResetEvent(true);

		// Token: 0x04001F87 RID: 8071
		private Thread copyThread;

		// Token: 0x04001F88 RID: 8072
		private int currentPos;

		// Token: 0x04001F89 RID: 8073
		private Stream stream;

		// Token: 0x04001F8A RID: 8074
		private bool isLoadCompleted;

		// Token: 0x04001F8B RID: 8075
		private Exception lastLoadException;

		// Token: 0x04001F8C RID: 8076
		private bool doesLoadAppearSynchronous;

		// Token: 0x04001F8D RID: 8077
		private byte[] streamData;

		// Token: 0x04001F8E RID: 8078
		private AsyncOperation asyncOperation;

		// Token: 0x04001F8F RID: 8079
		private readonly SendOrPostCallback loadAsyncOperationCompleted;

		// Token: 0x04001F90 RID: 8080
		private static readonly object EventLoadCompleted = new object();

		// Token: 0x04001F91 RID: 8081
		private static readonly object EventSoundLocationChanged = new object();

		// Token: 0x04001F92 RID: 8082
		private static readonly object EventStreamChanged = new object();

		// Token: 0x020007E0 RID: 2016
		private class IntSecurity
		{
			// Token: 0x060043AF RID: 17327 RVA: 0x0011CB66 File Offset: 0x0011AD66
			private IntSecurity()
			{
			}

			// Token: 0x17000F4E RID: 3918
			// (get) Token: 0x060043B0 RID: 17328 RVA: 0x0011CB6E File Offset: 0x0011AD6E
			internal static CodeAccessPermission SafeSubWindows
			{
				get
				{
					if (SoundPlayer.IntSecurity.safeSubWindows == null)
					{
						SoundPlayer.IntSecurity.safeSubWindows = new UIPermission(UIPermissionWindow.SafeSubWindows);
					}
					return SoundPlayer.IntSecurity.safeSubWindows;
				}
			}

			// Token: 0x040034C2 RID: 13506
			private static volatile CodeAccessPermission safeSubWindows;
		}

		// Token: 0x020007E1 RID: 2017
		private class NativeMethods
		{
			// Token: 0x060043B1 RID: 17329 RVA: 0x0011CB8D File Offset: 0x0011AD8D
			private NativeMethods()
			{
			}

			// Token: 0x040034C3 RID: 13507
			internal const int WAVE_FORMAT_PCM = 1;

			// Token: 0x040034C4 RID: 13508
			internal const int WAVE_FORMAT_ADPCM = 2;

			// Token: 0x040034C5 RID: 13509
			internal const int WAVE_FORMAT_IEEE_FLOAT = 3;

			// Token: 0x040034C6 RID: 13510
			internal const int MMIO_READ = 0;

			// Token: 0x040034C7 RID: 13511
			internal const int MMIO_ALLOCBUF = 65536;

			// Token: 0x040034C8 RID: 13512
			internal const int MMIO_FINDRIFF = 32;

			// Token: 0x040034C9 RID: 13513
			internal const int SND_SYNC = 0;

			// Token: 0x040034CA RID: 13514
			internal const int SND_ASYNC = 1;

			// Token: 0x040034CB RID: 13515
			internal const int SND_NODEFAULT = 2;

			// Token: 0x040034CC RID: 13516
			internal const int SND_MEMORY = 4;

			// Token: 0x040034CD RID: 13517
			internal const int SND_LOOP = 8;

			// Token: 0x040034CE RID: 13518
			internal const int SND_PURGE = 64;

			// Token: 0x040034CF RID: 13519
			internal const int SND_FILENAME = 131072;

			// Token: 0x040034D0 RID: 13520
			internal const int SND_NOSTOP = 16;

			// Token: 0x0200091F RID: 2335
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
			internal class MMCKINFO
			{
				// Token: 0x04003D91 RID: 15761
				internal int ckID;

				// Token: 0x04003D92 RID: 15762
				internal int cksize;

				// Token: 0x04003D93 RID: 15763
				internal int fccType;

				// Token: 0x04003D94 RID: 15764
				internal int dwDataOffset;

				// Token: 0x04003D95 RID: 15765
				internal int dwFlags;
			}

			// Token: 0x02000920 RID: 2336
			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
			internal class WAVEFORMATEX
			{
				// Token: 0x04003D96 RID: 15766
				internal short wFormatTag;

				// Token: 0x04003D97 RID: 15767
				internal short nChannels;

				// Token: 0x04003D98 RID: 15768
				internal int nSamplesPerSec;

				// Token: 0x04003D99 RID: 15769
				internal int nAvgBytesPerSec;

				// Token: 0x04003D9A RID: 15770
				internal short nBlockAlign;

				// Token: 0x04003D9B RID: 15771
				internal short wBitsPerSample;

				// Token: 0x04003D9C RID: 15772
				internal short cbSize;
			}
		}

		// Token: 0x020007E2 RID: 2018
		private class UnsafeNativeMethods
		{
			// Token: 0x060043B2 RID: 17330 RVA: 0x0011CB95 File Offset: 0x0011AD95
			private UnsafeNativeMethods()
			{
			}

			// Token: 0x060043B3 RID: 17331
			[DllImport("winmm.dll", CharSet = CharSet.Auto)]
			internal static extern bool PlaySound([MarshalAs(UnmanagedType.LPWStr)] string soundName, IntPtr hmod, int soundFlags);

			// Token: 0x060043B4 RID: 17332
			[DllImport("winmm.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			internal static extern bool PlaySound(byte[] soundName, IntPtr hmod, int soundFlags);

			// Token: 0x060043B5 RID: 17333
			[DllImport("winmm.dll", CharSet = CharSet.Auto)]
			internal static extern IntPtr mmioOpen(string fileName, IntPtr not_used, int flags);

			// Token: 0x060043B6 RID: 17334
			[DllImport("winmm.dll", CharSet = CharSet.Auto)]
			internal static extern int mmioAscend(IntPtr hMIO, SoundPlayer.NativeMethods.MMCKINFO lpck, int flags);

			// Token: 0x060043B7 RID: 17335
			[DllImport("winmm.dll", CharSet = CharSet.Auto)]
			internal static extern int mmioDescend(IntPtr hMIO, [MarshalAs(UnmanagedType.LPStruct)] SoundPlayer.NativeMethods.MMCKINFO lpck, [MarshalAs(UnmanagedType.LPStruct)] SoundPlayer.NativeMethods.MMCKINFO lcpkParent, int flags);

			// Token: 0x060043B8 RID: 17336
			[DllImport("winmm.dll", CharSet = CharSet.Auto)]
			internal static extern int mmioRead(IntPtr hMIO, [MarshalAs(UnmanagedType.LPArray)] byte[] wf, int cch);

			// Token: 0x060043B9 RID: 17337
			[DllImport("winmm.dll", CharSet = CharSet.Auto)]
			internal static extern int mmioClose(IntPtr hMIO, int flags);
		}
	}
}
