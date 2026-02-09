using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Win32;

namespace System.IO.Ports
{
	// Token: 0x02000410 RID: 1040
	[MonitoringDescription("SerialPortDesc")]
	public class SerialPort : Component
	{
		// Token: 0x1400003A RID: 58
		// (add) Token: 0x060026BB RID: 9915 RVA: 0x000B1CD8 File Offset: 0x000AFED8
		// (remove) Token: 0x060026BC RID: 9916 RVA: 0x000B1D10 File Offset: 0x000AFF10
		[MonitoringDescription("SerialErrorReceived")]
		public event SerialErrorReceivedEventHandler ErrorReceived;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x060026BD RID: 9917 RVA: 0x000B1D48 File Offset: 0x000AFF48
		// (remove) Token: 0x060026BE RID: 9918 RVA: 0x000B1D80 File Offset: 0x000AFF80
		[MonitoringDescription("SerialPinChanged")]
		public event SerialPinChangedEventHandler PinChanged;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060026BF RID: 9919 RVA: 0x000B1DB8 File Offset: 0x000AFFB8
		// (remove) Token: 0x060026C0 RID: 9920 RVA: 0x000B1DF0 File Offset: 0x000AFFF0
		[MonitoringDescription("SerialDataReceived")]
		public event SerialDataReceivedEventHandler DataReceived;

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x060026C1 RID: 9921 RVA: 0x000B1E25 File Offset: 0x000B0025
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Stream BaseStream
		{
			get
			{
				if (!this.IsOpen)
				{
					throw new InvalidOperationException(SR.GetString("BaseStream_Invalid_Not_Open"));
				}
				return this.internalSerialStream;
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x060026C2 RID: 9922 RVA: 0x000B1E45 File Offset: 0x000B0045
		// (set) Token: 0x060026C3 RID: 9923 RVA: 0x000B1E4D File Offset: 0x000B004D
		[Browsable(true)]
		[DefaultValue(9600)]
		[MonitoringDescription("BaudRate")]
		public int BaudRate
		{
			get
			{
				return this.baudRate;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("BaudRate", SR.GetString("ArgumentOutOfRange_NeedPosNum"));
				}
				if (this.IsOpen)
				{
					this.internalSerialStream.BaudRate = value;
				}
				this.baudRate = value;
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x060026C4 RID: 9924 RVA: 0x000B1E83 File Offset: 0x000B0083
		// (set) Token: 0x060026C5 RID: 9925 RVA: 0x000B1EA8 File Offset: 0x000B00A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool BreakState
		{
			get
			{
				if (!this.IsOpen)
				{
					throw new InvalidOperationException(SR.GetString("Port_not_open"));
				}
				return this.internalSerialStream.BreakState;
			}
			set
			{
				if (!this.IsOpen)
				{
					throw new InvalidOperationException(SR.GetString("Port_not_open"));
				}
				this.internalSerialStream.BreakState = value;
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x060026C6 RID: 9926 RVA: 0x000B1ECE File Offset: 0x000B00CE
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int BytesToWrite
		{
			get
			{
				if (!this.IsOpen)
				{
					throw new InvalidOperationException(SR.GetString("Port_not_open"));
				}
				return this.internalSerialStream.BytesToWrite;
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x060026C7 RID: 9927 RVA: 0x000B1EF3 File Offset: 0x000B00F3
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int BytesToRead
		{
			get
			{
				if (!this.IsOpen)
				{
					throw new InvalidOperationException(SR.GetString("Port_not_open"));
				}
				return this.internalSerialStream.BytesToRead + this.CachedBytesToRead;
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x060026C8 RID: 9928 RVA: 0x000B1F1F File Offset: 0x000B011F
		private int CachedBytesToRead
		{
			get
			{
				return this.readLen - this.readPos;
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x060026C9 RID: 9929 RVA: 0x000B1F2E File Offset: 0x000B012E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool CDHolding
		{
			get
			{
				if (!this.IsOpen)
				{
					throw new InvalidOperationException(SR.GetString("Port_not_open"));
				}
				return this.internalSerialStream.CDHolding;
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x060026CA RID: 9930 RVA: 0x000B1F53 File Offset: 0x000B0153
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool CtsHolding
		{
			get
			{
				if (!this.IsOpen)
				{
					throw new InvalidOperationException(SR.GetString("Port_not_open"));
				}
				return this.internalSerialStream.CtsHolding;
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x060026CB RID: 9931 RVA: 0x000B1F78 File Offset: 0x000B0178
		// (set) Token: 0x060026CC RID: 9932 RVA: 0x000B1F80 File Offset: 0x000B0180
		[Browsable(true)]
		[DefaultValue(8)]
		[MonitoringDescription("DataBits")]
		public int DataBits
		{
			get
			{
				return this.dataBits;
			}
			set
			{
				if (value < 5 || value > 8)
				{
					throw new ArgumentOutOfRangeException("DataBits", SR.GetString("ArgumentOutOfRange_Bounds_Lower_Upper", new object[]
					{
						5,
						8
					}));
				}
				if (this.IsOpen)
				{
					this.internalSerialStream.DataBits = value;
				}
				this.dataBits = value;
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x060026CD RID: 9933 RVA: 0x000B1FDD File Offset: 0x000B01DD
		// (set) Token: 0x060026CE RID: 9934 RVA: 0x000B1FE5 File Offset: 0x000B01E5
		[Browsable(true)]
		[DefaultValue(false)]
		[MonitoringDescription("DiscardNull")]
		public bool DiscardNull
		{
			get
			{
				return this.discardNull;
			}
			set
			{
				if (this.IsOpen)
				{
					this.internalSerialStream.DiscardNull = value;
				}
				this.discardNull = value;
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x060026CF RID: 9935 RVA: 0x000B2002 File Offset: 0x000B0202
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool DsrHolding
		{
			get
			{
				if (!this.IsOpen)
				{
					throw new InvalidOperationException(SR.GetString("Port_not_open"));
				}
				return this.internalSerialStream.DsrHolding;
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x060026D0 RID: 9936 RVA: 0x000B2027 File Offset: 0x000B0227
		// (set) Token: 0x060026D1 RID: 9937 RVA: 0x000B2048 File Offset: 0x000B0248
		[Browsable(true)]
		[DefaultValue(false)]
		[MonitoringDescription("DtrEnable")]
		public bool DtrEnable
		{
			get
			{
				if (this.IsOpen)
				{
					this.dtrEnable = this.internalSerialStream.DtrEnable;
				}
				return this.dtrEnable;
			}
			set
			{
				if (this.IsOpen)
				{
					this.internalSerialStream.DtrEnable = value;
				}
				this.dtrEnable = value;
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x060026D2 RID: 9938 RVA: 0x000B2065 File Offset: 0x000B0265
		// (set) Token: 0x060026D3 RID: 9939 RVA: 0x000B2070 File Offset: 0x000B0270
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[MonitoringDescription("Encoding")]
		public Encoding Encoding
		{
			get
			{
				return this.encoding;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Encoding");
				}
				if (!(value is ASCIIEncoding) && !(value is UTF8Encoding) && !(value is UnicodeEncoding) && !(value is UTF32Encoding) && ((value.CodePage >= 50000 && value.CodePage != 54936) || !(value.GetType().Assembly == typeof(string).Assembly)))
				{
					throw new ArgumentException(SR.GetString("NotSupportedEncoding", new object[]
					{
						value.WebName
					}), "value");
				}
				this.encoding = value;
				this.decoder = this.encoding.GetDecoder();
				this.maxByteCountForSingleChar = this.encoding.GetMaxByteCount(1);
				this.singleCharBuffer = null;
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x060026D4 RID: 9940 RVA: 0x000B213B File Offset: 0x000B033B
		// (set) Token: 0x060026D5 RID: 9941 RVA: 0x000B2143 File Offset: 0x000B0343
		[Browsable(true)]
		[DefaultValue(Handshake.None)]
		[MonitoringDescription("Handshake")]
		public Handshake Handshake
		{
			get
			{
				return this.handshake;
			}
			set
			{
				if (value < Handshake.None || value > Handshake.RequestToSendXOnXOff)
				{
					throw new ArgumentOutOfRangeException("Handshake", SR.GetString("ArgumentOutOfRange_Enum"));
				}
				if (this.IsOpen)
				{
					this.internalSerialStream.Handshake = value;
				}
				this.handshake = value;
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x060026D6 RID: 9942 RVA: 0x000B217D File Offset: 0x000B037D
		[Browsable(false)]
		public bool IsOpen
		{
			get
			{
				return this.internalSerialStream != null && this.internalSerialStream.IsOpen;
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x060026D7 RID: 9943 RVA: 0x000B2194 File Offset: 0x000B0394
		// (set) Token: 0x060026D8 RID: 9944 RVA: 0x000B219C File Offset: 0x000B039C
		[Browsable(false)]
		[DefaultValue("\n")]
		[MonitoringDescription("NewLine")]
		public string NewLine
		{
			get
			{
				return this.newLine;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(SR.GetString("InvalidNullEmptyArgument", new object[]
					{
						"NewLine"
					}));
				}
				this.newLine = value;
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x060026D9 RID: 9945 RVA: 0x000B21D4 File Offset: 0x000B03D4
		// (set) Token: 0x060026DA RID: 9946 RVA: 0x000B21DC File Offset: 0x000B03DC
		[Browsable(true)]
		[DefaultValue(Parity.None)]
		[MonitoringDescription("Parity")]
		public Parity Parity
		{
			get
			{
				return this.parity;
			}
			set
			{
				if (value < Parity.None || value > Parity.Space)
				{
					throw new ArgumentOutOfRangeException("Parity", SR.GetString("ArgumentOutOfRange_Enum"));
				}
				if (this.IsOpen)
				{
					this.internalSerialStream.Parity = value;
				}
				this.parity = value;
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x060026DB RID: 9947 RVA: 0x000B2216 File Offset: 0x000B0416
		// (set) Token: 0x060026DC RID: 9948 RVA: 0x000B221E File Offset: 0x000B041E
		[Browsable(true)]
		[DefaultValue(63)]
		[MonitoringDescription("ParityReplace")]
		public byte ParityReplace
		{
			get
			{
				return this.parityReplace;
			}
			set
			{
				if (this.IsOpen)
				{
					this.internalSerialStream.ParityReplace = value;
				}
				this.parityReplace = value;
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x060026DD RID: 9949 RVA: 0x000B223B File Offset: 0x000B043B
		// (set) Token: 0x060026DE RID: 9950 RVA: 0x000B2244 File Offset: 0x000B0444
		[Browsable(true)]
		[DefaultValue("COM1")]
		[MonitoringDescription("PortName")]
		public string PortName
		{
			get
			{
				return this.portName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("PortName");
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(SR.GetString("PortNameEmpty_String"), "PortName");
				}
				if (value.StartsWith("\\\\", StringComparison.Ordinal))
				{
					throw new ArgumentException(SR.GetString("Arg_SecurityException"), "PortName");
				}
				if (this.IsOpen)
				{
					throw new InvalidOperationException(SR.GetString("Cant_be_set_when_open", new object[]
					{
						"PortName"
					}));
				}
				this.portName = value;
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x060026DF RID: 9951 RVA: 0x000B22CC File Offset: 0x000B04CC
		// (set) Token: 0x060026E0 RID: 9952 RVA: 0x000B22D4 File Offset: 0x000B04D4
		[Browsable(true)]
		[DefaultValue(4096)]
		[MonitoringDescription("ReadBufferSize")]
		public int ReadBufferSize
		{
			get
			{
				return this.readBufferSize;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.IsOpen)
				{
					throw new InvalidOperationException(SR.GetString("Cant_be_set_when_open", new object[]
					{
						"value"
					}));
				}
				this.readBufferSize = value;
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x060026E1 RID: 9953 RVA: 0x000B2312 File Offset: 0x000B0512
		// (set) Token: 0x060026E2 RID: 9954 RVA: 0x000B231A File Offset: 0x000B051A
		[Browsable(true)]
		[DefaultValue(-1)]
		[MonitoringDescription("ReadTimeout")]
		public int ReadTimeout
		{
			get
			{
				return this.readTimeout;
			}
			set
			{
				if (value < 0 && value != -1)
				{
					throw new ArgumentOutOfRangeException("ReadTimeout", SR.GetString("ArgumentOutOfRange_Timeout"));
				}
				if (this.IsOpen)
				{
					this.internalSerialStream.ReadTimeout = value;
				}
				this.readTimeout = value;
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x060026E3 RID: 9955 RVA: 0x000B2354 File Offset: 0x000B0554
		// (set) Token: 0x060026E4 RID: 9956 RVA: 0x000B235C File Offset: 0x000B055C
		[Browsable(true)]
		[DefaultValue(1)]
		[MonitoringDescription("ReceivedBytesThreshold")]
		public int ReceivedBytesThreshold
		{
			get
			{
				return this.receivedBytesThreshold;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("ReceivedBytesThreshold", SR.GetString("ArgumentOutOfRange_NeedPosNum"));
				}
				this.receivedBytesThreshold = value;
				if (this.IsOpen)
				{
					SerialDataReceivedEventArgs e = new SerialDataReceivedEventArgs(SerialData.Chars);
					this.CatchReceivedEvents(this, e);
				}
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x060026E5 RID: 9957 RVA: 0x000B23A0 File Offset: 0x000B05A0
		// (set) Token: 0x060026E6 RID: 9958 RVA: 0x000B23C1 File Offset: 0x000B05C1
		[Browsable(true)]
		[DefaultValue(false)]
		[MonitoringDescription("RtsEnable")]
		public bool RtsEnable
		{
			get
			{
				if (this.IsOpen)
				{
					this.rtsEnable = this.internalSerialStream.RtsEnable;
				}
				return this.rtsEnable;
			}
			set
			{
				if (this.IsOpen)
				{
					this.internalSerialStream.RtsEnable = value;
				}
				this.rtsEnable = value;
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x060026E7 RID: 9959 RVA: 0x000B23DE File Offset: 0x000B05DE
		// (set) Token: 0x060026E8 RID: 9960 RVA: 0x000B23E6 File Offset: 0x000B05E6
		[Browsable(true)]
		[DefaultValue(StopBits.One)]
		[MonitoringDescription("StopBits")]
		public StopBits StopBits
		{
			get
			{
				return this.stopBits;
			}
			set
			{
				if (value < StopBits.One || value > StopBits.OnePointFive)
				{
					throw new ArgumentOutOfRangeException("StopBits", SR.GetString("ArgumentOutOfRange_Enum"));
				}
				if (this.IsOpen)
				{
					this.internalSerialStream.StopBits = value;
				}
				this.stopBits = value;
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x060026E9 RID: 9961 RVA: 0x000B2420 File Offset: 0x000B0620
		// (set) Token: 0x060026EA RID: 9962 RVA: 0x000B2428 File Offset: 0x000B0628
		[Browsable(true)]
		[DefaultValue(2048)]
		[MonitoringDescription("WriteBufferSize")]
		public int WriteBufferSize
		{
			get
			{
				return this.writeBufferSize;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.IsOpen)
				{
					throw new InvalidOperationException(SR.GetString("Cant_be_set_when_open", new object[]
					{
						"value"
					}));
				}
				this.writeBufferSize = value;
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x060026EB RID: 9963 RVA: 0x000B2466 File Offset: 0x000B0666
		// (set) Token: 0x060026EC RID: 9964 RVA: 0x000B246E File Offset: 0x000B066E
		[Browsable(true)]
		[DefaultValue(-1)]
		[MonitoringDescription("WriteTimeout")]
		public int WriteTimeout
		{
			get
			{
				return this.writeTimeout;
			}
			set
			{
				if (value <= 0 && value != -1)
				{
					throw new ArgumentOutOfRangeException("WriteTimeout", SR.GetString("ArgumentOutOfRange_WriteTimeout"));
				}
				if (this.IsOpen)
				{
					this.internalSerialStream.WriteTimeout = value;
				}
				this.writeTimeout = value;
			}
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x000B24A8 File Offset: 0x000B06A8
		public SerialPort(IContainer container)
		{
			container.Add(this);
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x000B256C File Offset: 0x000B076C
		public SerialPort()
		{
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x000B2629 File Offset: 0x000B0829
		public SerialPort(string portName) : this(portName, 9600, Parity.None, 8, StopBits.One)
		{
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x000B263A File Offset: 0x000B083A
		public SerialPort(string portName, int baudRate) : this(portName, baudRate, Parity.None, 8, StopBits.One)
		{
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x000B2647 File Offset: 0x000B0847
		public SerialPort(string portName, int baudRate, Parity parity) : this(portName, baudRate, parity, 8, StopBits.One)
		{
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x000B2654 File Offset: 0x000B0854
		public SerialPort(string portName, int baudRate, Parity parity, int dataBits) : this(portName, baudRate, parity, dataBits, StopBits.One)
		{
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x000B2664 File Offset: 0x000B0864
		public SerialPort(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits)
		{
			this.PortName = portName;
			this.BaudRate = baudRate;
			this.Parity = parity;
			this.DataBits = dataBits;
			this.StopBits = stopBits;
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x000B2746 File Offset: 0x000B0946
		public void Close()
		{
			base.Dispose();
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x000B274E File Offset: 0x000B094E
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.IsOpen)
			{
				this.internalSerialStream.Flush();
				this.internalSerialStream.Close();
				this.internalSerialStream = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x000B2780 File Offset: 0x000B0980
		public void DiscardInBuffer()
		{
			if (!this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_not_open"));
			}
			this.internalSerialStream.DiscardInBuffer();
			this.readPos = (this.readLen = 0);
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x000B27C0 File Offset: 0x000B09C0
		public void DiscardOutBuffer()
		{
			if (!this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_not_open"));
			}
			this.internalSerialStream.DiscardOutBuffer();
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x000B27E8 File Offset: 0x000B09E8
		public static string[] GetPortNames()
		{
			RegistryKey registryKey = null;
			RegistryKey registryKey2 = null;
			string[] array = null;
			RegistryPermission registryPermission = new RegistryPermission(RegistryPermissionAccess.Read, "HKEY_LOCAL_MACHINE\\HARDWARE\\DEVICEMAP\\SERIALCOMM");
			registryPermission.Assert();
			try
			{
				registryKey = Registry.LocalMachine;
				registryKey2 = registryKey.OpenSubKey("HARDWARE\\DEVICEMAP\\SERIALCOMM", false);
				if (registryKey2 != null)
				{
					string[] valueNames = registryKey2.GetValueNames();
					array = new string[valueNames.Length];
					for (int i = 0; i < valueNames.Length; i++)
					{
						array[i] = (string)registryKey2.GetValue(valueNames[i]);
					}
				}
			}
			finally
			{
				if (registryKey != null)
				{
					registryKey.Close();
				}
				if (registryKey2 != null)
				{
					registryKey2.Close();
				}
				CodeAccessPermission.RevertAssert();
			}
			if (array == null)
			{
				array = new string[0];
			}
			return array;
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x000B2894 File Offset: 0x000B0A94
		public void Open()
		{
			if (this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_already_open"));
			}
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
			this.internalSerialStream = new SerialStream(this.portName, this.baudRate, this.parity, this.dataBits, this.stopBits, this.readTimeout, this.writeTimeout, this.handshake, this.dtrEnable, this.rtsEnable, this.discardNull, this.parityReplace);
			this.internalSerialStream.SetBufferSizes(this.readBufferSize, this.writeBufferSize);
			this.internalSerialStream.ErrorReceived += this.CatchErrorEvents;
			this.internalSerialStream.PinChanged += this.CatchPinChangedEvents;
			this.internalSerialStream.DataReceived += this.CatchReceivedEvents;
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x000B2974 File Offset: 0x000B0B74
		public int Read(byte[] buffer, int offset, int count)
		{
			if (!this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_not_open"));
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", SR.GetString("ArgumentNull_Buffer"));
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", SR.GetString("ArgumentOutOfRange_NeedNonNegNumRequired"));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", SR.GetString("ArgumentOutOfRange_NeedNonNegNumRequired"));
			}
			if (buffer.Length - offset < count)
			{
				throw new ArgumentException(SR.GetString("Argument_InvalidOffLen"));
			}
			int num = 0;
			if (this.CachedBytesToRead >= 1)
			{
				num = Math.Min(this.CachedBytesToRead, count);
				Buffer.BlockCopy(this.inBuffer, this.readPos, buffer, offset, num);
				this.readPos += num;
				if (num == count)
				{
					if (this.readPos == this.readLen)
					{
						this.readPos = (this.readLen = 0);
					}
					return count;
				}
				if (this.BytesToRead == 0)
				{
					return num;
				}
			}
			this.readLen = (this.readPos = 0);
			int count2 = count - num;
			num += this.internalSerialStream.Read(buffer, offset + num, count2);
			this.decoder.Reset();
			return num;
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x000B2A96 File Offset: 0x000B0C96
		public int ReadChar()
		{
			if (!this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_not_open"));
			}
			return this.ReadOneChar(this.readTimeout);
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x000B2ABC File Offset: 0x000B0CBC
		private int ReadOneChar(int timeout)
		{
			int num = 0;
			if (this.decoder.GetCharCount(this.inBuffer, this.readPos, this.CachedBytesToRead) != 0)
			{
				int num2 = this.readPos;
				do
				{
					this.readPos++;
				}
				while (this.decoder.GetCharCount(this.inBuffer, num2, this.readPos - num2) < 1);
				try
				{
					this.decoder.GetChars(this.inBuffer, num2, this.readPos - num2, this.oneChar, 0);
				}
				catch
				{
					this.readPos = num2;
					throw;
				}
				return (int)this.oneChar[0];
			}
			if (timeout != 0)
			{
				int tickCount = Environment.TickCount;
				for (;;)
				{
					int num3;
					if (timeout == -1)
					{
						num3 = this.internalSerialStream.ReadByte(-1);
					}
					else
					{
						if (timeout - num < 0)
						{
							break;
						}
						num3 = this.internalSerialStream.ReadByte(timeout - num);
						num = Environment.TickCount - tickCount;
					}
					this.MaybeResizeBuffer(1);
					byte[] array = this.inBuffer;
					int num4 = this.readLen;
					this.readLen = num4 + 1;
					array[num4] = (byte)num3;
					if (this.decoder.GetCharCount(this.inBuffer, this.readPos, this.readLen - this.readPos) >= 1)
					{
						goto Block_8;
					}
				}
				throw new TimeoutException();
				Block_8:
				this.decoder.GetChars(this.inBuffer, this.readPos, this.readLen - this.readPos, this.oneChar, 0);
				this.readLen = (this.readPos = 0);
				return (int)this.oneChar[0];
			}
			int num5 = this.internalSerialStream.BytesToRead;
			if (num5 == 0)
			{
				num5 = 1;
			}
			this.MaybeResizeBuffer(num5);
			this.readLen += this.internalSerialStream.Read(this.inBuffer, this.readLen, num5);
			if (this.ReadBufferIntoChars(this.oneChar, 0, 1, false) == 0)
			{
				throw new TimeoutException();
			}
			return (int)this.oneChar[0];
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x000B2C9C File Offset: 0x000B0E9C
		public int Read(char[] buffer, int offset, int count)
		{
			if (!this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_not_open"));
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", SR.GetString("ArgumentNull_Buffer"));
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", SR.GetString("ArgumentOutOfRange_NeedNonNegNumRequired"));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", SR.GetString("ArgumentOutOfRange_NeedNonNegNumRequired"));
			}
			if (buffer.Length - offset < count)
			{
				throw new ArgumentException(SR.GetString("Argument_InvalidOffLen"));
			}
			return this.InternalRead(buffer, offset, count, this.readTimeout, false);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x000B2D34 File Offset: 0x000B0F34
		private int InternalRead(char[] buffer, int offset, int count, int timeout, bool countMultiByteCharsAsOne)
		{
			if (count == 0)
			{
				return 0;
			}
			int tickCount = Environment.TickCount;
			int bytesToRead = this.internalSerialStream.BytesToRead;
			this.MaybeResizeBuffer(bytesToRead);
			this.readLen += this.internalSerialStream.Read(this.inBuffer, this.readLen, bytesToRead);
			int charCount = this.decoder.GetCharCount(this.inBuffer, this.readPos, this.CachedBytesToRead);
			if (charCount > 0)
			{
				return this.ReadBufferIntoChars(buffer, offset, count, countMultiByteCharsAsOne);
			}
			if (timeout == 0)
			{
				throw new TimeoutException();
			}
			int maxByteCount = this.Encoding.GetMaxByteCount(count);
			int num;
			for (;;)
			{
				this.MaybeResizeBuffer(maxByteCount);
				this.readLen += this.internalSerialStream.Read(this.inBuffer, this.readLen, maxByteCount);
				num = this.ReadBufferIntoChars(buffer, offset, count, countMultiByteCharsAsOne);
				if (num > 0)
				{
					break;
				}
				if (timeout != -1 && timeout - SerialPort.GetElapsedTime(Environment.TickCount, tickCount) <= 0)
				{
					goto Block_6;
				}
			}
			return num;
			Block_6:
			throw new TimeoutException();
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x000B2E28 File Offset: 0x000B1028
		private int ReadBufferIntoChars(char[] buffer, int offset, int count, bool countMultiByteCharsAsOne)
		{
			int num = Math.Min(count, this.CachedBytesToRead);
			DecoderReplacementFallback decoderReplacementFallback = this.encoding.DecoderFallback as DecoderReplacementFallback;
			if (this.encoding.IsSingleByte && this.encoding.GetMaxCharCount(num) == num && decoderReplacementFallback != null && decoderReplacementFallback.MaxCharCount == 1)
			{
				this.decoder.GetChars(this.inBuffer, this.readPos, num, buffer, offset);
				this.readPos += num;
				if (this.readPos == this.readLen)
				{
					this.readPos = (this.readLen = 0);
				}
				return num;
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = this.readPos;
			do
			{
				int num5 = Math.Min(count - num3, this.readLen - this.readPos - num2);
				if (num5 <= 0)
				{
					break;
				}
				num2 += num5;
				num5 = this.readPos + num2 - num4;
				int charCount = this.decoder.GetCharCount(this.inBuffer, num4, num5);
				if (charCount > 0)
				{
					if (num3 + charCount > count && !countMultiByteCharsAsOne)
					{
						break;
					}
					int num6 = num5;
					do
					{
						num6--;
					}
					while (this.decoder.GetCharCount(this.inBuffer, num4, num6) == charCount);
					this.decoder.GetChars(this.inBuffer, num4, num6 + 1, buffer, offset + num3);
					num4 = num4 + num6 + 1;
				}
				num3 += charCount;
			}
			while (num3 < count && num2 < this.CachedBytesToRead);
			this.readPos = num4;
			if (this.readPos == this.readLen)
			{
				this.readPos = (this.readLen = 0);
			}
			return num3;
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x000B2FB8 File Offset: 0x000B11B8
		public int ReadByte()
		{
			if (!this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_not_open"));
			}
			if (this.readLen != this.readPos)
			{
				byte[] array = this.inBuffer;
				int num = this.readPos;
				this.readPos = num + 1;
				return array[num];
			}
			this.decoder.Reset();
			return this.internalSerialStream.ReadByte();
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x000B301C File Offset: 0x000B121C
		public string ReadExisting()
		{
			if (!this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_not_open"));
			}
			byte[] array = new byte[this.BytesToRead];
			if (this.readPos < this.readLen)
			{
				Buffer.BlockCopy(this.inBuffer, this.readPos, array, 0, this.CachedBytesToRead);
			}
			this.internalSerialStream.Read(array, this.CachedBytesToRead, array.Length - this.CachedBytesToRead);
			Decoder decoder = this.Encoding.GetDecoder();
			int charCount = decoder.GetCharCount(array, 0, array.Length);
			int num = array.Length;
			if (charCount == 0)
			{
				Buffer.BlockCopy(array, 0, this.inBuffer, 0, array.Length);
				this.readPos = 0;
				this.readLen = array.Length;
				return "";
			}
			do
			{
				decoder.Reset();
				num--;
			}
			while (decoder.GetCharCount(array, 0, num) == charCount);
			this.readPos = 0;
			this.readLen = array.Length - (num + 1);
			Buffer.BlockCopy(array, num + 1, this.inBuffer, 0, array.Length - (num + 1));
			return this.Encoding.GetString(array, 0, num + 1);
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x000B3128 File Offset: 0x000B1328
		public string ReadLine()
		{
			return this.ReadTo(this.NewLine);
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x000B3138 File Offset: 0x000B1338
		public string ReadTo(string value)
		{
			if (!this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_not_open"));
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(SR.GetString("InvalidNullEmptyArgument", new object[]
				{
					"value"
				}));
			}
			int tickCount = Environment.TickCount;
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			char c = value[value.Length - 1];
			int bytesToRead = this.internalSerialStream.BytesToRead;
			this.MaybeResizeBuffer(bytesToRead);
			this.readLen += this.internalSerialStream.Read(this.inBuffer, this.readLen, bytesToRead);
			int num2 = this.readPos;
			if (this.singleCharBuffer == null)
			{
				this.singleCharBuffer = new char[this.maxByteCountForSingleChar];
			}
			string result;
			try
			{
				for (;;)
				{
					int num3;
					if (this.readTimeout == -1)
					{
						num3 = this.InternalRead(this.singleCharBuffer, 0, 1, this.readTimeout, true);
					}
					else
					{
						if (this.readTimeout - num < 0)
						{
							break;
						}
						int tickCount2 = Environment.TickCount;
						num3 = this.InternalRead(this.singleCharBuffer, 0, 1, this.readTimeout - num, true);
						num += Environment.TickCount - tickCount2;
					}
					stringBuilder.Append(this.singleCharBuffer, 0, num3);
					if (c == this.singleCharBuffer[num3 - 1] && stringBuilder.Length >= value.Length)
					{
						bool flag = true;
						for (int i = 2; i <= value.Length; i++)
						{
							if (value[value.Length - i] != stringBuilder[stringBuilder.Length - i])
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							goto Block_11;
						}
					}
				}
				throw new TimeoutException();
				Block_11:
				string text = stringBuilder.ToString(0, stringBuilder.Length - value.Length);
				if (this.readPos == this.readLen)
				{
					this.readPos = (this.readLen = 0);
				}
				result = text;
			}
			catch
			{
				byte[] bytes = this.encoding.GetBytes(stringBuilder.ToString());
				if (bytes.Length != 0)
				{
					int cachedBytesToRead = this.CachedBytesToRead;
					byte[] array = new byte[cachedBytesToRead];
					if (cachedBytesToRead > 0)
					{
						Buffer.BlockCopy(this.inBuffer, this.readPos, array, 0, cachedBytesToRead);
					}
					this.readPos = 0;
					this.readLen = 0;
					this.MaybeResizeBuffer(bytes.Length + cachedBytesToRead);
					Buffer.BlockCopy(bytes, 0, this.inBuffer, this.readLen, bytes.Length);
					this.readLen += bytes.Length;
					if (cachedBytesToRead > 0)
					{
						Buffer.BlockCopy(array, 0, this.inBuffer, this.readLen, cachedBytesToRead);
						this.readLen += cachedBytesToRead;
					}
				}
				throw;
			}
			return result;
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x000B33F8 File Offset: 0x000B15F8
		public void Write(string text)
		{
			if (!this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_not_open"));
			}
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (text.Length == 0)
			{
				return;
			}
			byte[] bytes = this.encoding.GetBytes(text);
			this.internalSerialStream.Write(bytes, 0, bytes.Length, this.writeTimeout);
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x000B3458 File Offset: 0x000B1658
		public void Write(char[] buffer, int offset, int count)
		{
			if (!this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_not_open"));
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", SR.GetString("ArgumentOutOfRange_NeedNonNegNumRequired"));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", SR.GetString("ArgumentOutOfRange_NeedNonNegNumRequired"));
			}
			if (buffer.Length - offset < count)
			{
				throw new ArgumentException(SR.GetString("Argument_InvalidOffLen"));
			}
			if (buffer.Length == 0)
			{
				return;
			}
			byte[] bytes = this.Encoding.GetBytes(buffer, offset, count);
			this.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x000B34F4 File Offset: 0x000B16F4
		public void Write(byte[] buffer, int offset, int count)
		{
			if (!this.IsOpen)
			{
				throw new InvalidOperationException(SR.GetString("Port_not_open"));
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", SR.GetString("ArgumentNull_Buffer"));
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", SR.GetString("ArgumentOutOfRange_NeedNonNegNumRequired"));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", SR.GetString("ArgumentOutOfRange_NeedNonNegNumRequired"));
			}
			if (buffer.Length - offset < count)
			{
				throw new ArgumentException(SR.GetString("Argument_InvalidOffLen"));
			}
			if (buffer.Length == 0)
			{
				return;
			}
			this.internalSerialStream.Write(buffer, offset, count, this.writeTimeout);
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x000B3594 File Offset: 0x000B1794
		public void WriteLine(string text)
		{
			this.Write(text + this.NewLine);
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x000B35A8 File Offset: 0x000B17A8
		private void CatchErrorEvents(object src, SerialErrorReceivedEventArgs e)
		{
			SerialErrorReceivedEventHandler errorReceived = this.ErrorReceived;
			SerialStream serialStream = this.internalSerialStream;
			if (errorReceived != null && serialStream != null)
			{
				SerialStream obj = serialStream;
				lock (obj)
				{
					if (serialStream.IsOpen)
					{
						errorReceived(this, e);
					}
				}
			}
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x000B3604 File Offset: 0x000B1804
		private void CatchPinChangedEvents(object src, SerialPinChangedEventArgs e)
		{
			SerialPinChangedEventHandler pinChanged = this.PinChanged;
			SerialStream serialStream = this.internalSerialStream;
			if (pinChanged != null && serialStream != null)
			{
				SerialStream obj = serialStream;
				lock (obj)
				{
					if (serialStream.IsOpen)
					{
						pinChanged(this, e);
					}
				}
			}
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x000B3660 File Offset: 0x000B1860
		private void CatchReceivedEvents(object src, SerialDataReceivedEventArgs e)
		{
			SerialDataReceivedEventHandler dataReceived = this.DataReceived;
			SerialStream serialStream = this.internalSerialStream;
			if (dataReceived != null && serialStream != null)
			{
				SerialStream obj = serialStream;
				lock (obj)
				{
					bool flag2 = false;
					try
					{
						flag2 = (serialStream.IsOpen && (SerialData.Eof == e.EventType || this.BytesToRead >= this.receivedBytesThreshold));
					}
					catch
					{
					}
					finally
					{
						if (flag2)
						{
							dataReceived(this, e);
						}
					}
				}
			}
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x000B3700 File Offset: 0x000B1900
		private void CompactBuffer()
		{
			Buffer.BlockCopy(this.inBuffer, this.readPos, this.inBuffer, 0, this.CachedBytesToRead);
			this.readLen = this.CachedBytesToRead;
			this.readPos = 0;
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x000B3734 File Offset: 0x000B1934
		private void MaybeResizeBuffer(int additionalByteLength)
		{
			if (additionalByteLength + this.readLen <= this.inBuffer.Length)
			{
				return;
			}
			if (this.CachedBytesToRead + additionalByteLength <= this.inBuffer.Length / 2)
			{
				this.CompactBuffer();
				return;
			}
			int num = Math.Max(this.CachedBytesToRead + additionalByteLength, this.inBuffer.Length * 2);
			byte[] dst = new byte[num];
			Buffer.BlockCopy(this.inBuffer, this.readPos, dst, 0, this.CachedBytesToRead);
			this.readLen = this.CachedBytesToRead;
			this.readPos = 0;
			this.inBuffer = dst;
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x000B37C4 File Offset: 0x000B19C4
		private static int GetElapsedTime(int currentTickCount, int startTickCount)
		{
			int num = currentTickCount - startTickCount;
			if (num < 0)
			{
				return int.MaxValue;
			}
			return num;
		}

		// Token: 0x040020EE RID: 8430
		public const int InfiniteTimeout = -1;

		// Token: 0x040020EF RID: 8431
		private const int defaultDataBits = 8;

		// Token: 0x040020F0 RID: 8432
		private const Parity defaultParity = Parity.None;

		// Token: 0x040020F1 RID: 8433
		private const StopBits defaultStopBits = StopBits.One;

		// Token: 0x040020F2 RID: 8434
		private const Handshake defaultHandshake = Handshake.None;

		// Token: 0x040020F3 RID: 8435
		private const int defaultBufferSize = 1024;

		// Token: 0x040020F4 RID: 8436
		private const string defaultPortName = "COM1";

		// Token: 0x040020F5 RID: 8437
		private const int defaultBaudRate = 9600;

		// Token: 0x040020F6 RID: 8438
		private const bool defaultDtrEnable = false;

		// Token: 0x040020F7 RID: 8439
		private const bool defaultRtsEnable = false;

		// Token: 0x040020F8 RID: 8440
		private const bool defaultDiscardNull = false;

		// Token: 0x040020F9 RID: 8441
		private const byte defaultParityReplace = 63;

		// Token: 0x040020FA RID: 8442
		private const int defaultReceivedBytesThreshold = 1;

		// Token: 0x040020FB RID: 8443
		private const int defaultReadTimeout = -1;

		// Token: 0x040020FC RID: 8444
		private const int defaultWriteTimeout = -1;

		// Token: 0x040020FD RID: 8445
		private const int defaultReadBufferSize = 4096;

		// Token: 0x040020FE RID: 8446
		private const int defaultWriteBufferSize = 2048;

		// Token: 0x040020FF RID: 8447
		private const int maxDataBits = 8;

		// Token: 0x04002100 RID: 8448
		private const int minDataBits = 5;

		// Token: 0x04002101 RID: 8449
		private const string defaultNewLine = "\n";

		// Token: 0x04002102 RID: 8450
		private const string SERIAL_NAME = "\\Device\\Serial";

		// Token: 0x04002103 RID: 8451
		private int baudRate = 9600;

		// Token: 0x04002104 RID: 8452
		private int dataBits = 8;

		// Token: 0x04002105 RID: 8453
		private Parity parity;

		// Token: 0x04002106 RID: 8454
		private StopBits stopBits = StopBits.One;

		// Token: 0x04002107 RID: 8455
		private string portName = "COM1";

		// Token: 0x04002108 RID: 8456
		private Encoding encoding = Encoding.ASCII;

		// Token: 0x04002109 RID: 8457
		private Decoder decoder = Encoding.ASCII.GetDecoder();

		// Token: 0x0400210A RID: 8458
		private int maxByteCountForSingleChar = Encoding.ASCII.GetMaxByteCount(1);

		// Token: 0x0400210B RID: 8459
		private Handshake handshake;

		// Token: 0x0400210C RID: 8460
		private int readTimeout = -1;

		// Token: 0x0400210D RID: 8461
		private int writeTimeout = -1;

		// Token: 0x0400210E RID: 8462
		private int receivedBytesThreshold = 1;

		// Token: 0x0400210F RID: 8463
		private bool discardNull;

		// Token: 0x04002110 RID: 8464
		private bool dtrEnable;

		// Token: 0x04002111 RID: 8465
		private bool rtsEnable;

		// Token: 0x04002112 RID: 8466
		private byte parityReplace = 63;

		// Token: 0x04002113 RID: 8467
		private string newLine = "\n";

		// Token: 0x04002114 RID: 8468
		private int readBufferSize = 4096;

		// Token: 0x04002115 RID: 8469
		private int writeBufferSize = 2048;

		// Token: 0x04002116 RID: 8470
		private SerialStream internalSerialStream;

		// Token: 0x04002117 RID: 8471
		private byte[] inBuffer = new byte[1024];

		// Token: 0x04002118 RID: 8472
		private int readPos;

		// Token: 0x04002119 RID: 8473
		private int readLen;

		// Token: 0x0400211A RID: 8474
		private char[] oneChar = new char[1];

		// Token: 0x0400211B RID: 8475
		private char[] singleCharBuffer;
	}
}
