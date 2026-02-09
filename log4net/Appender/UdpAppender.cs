using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000033 RID: 51
	public class UdpAppender : AppenderSkeleton
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x000079AC File Offset: 0x000069AC
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x000079C4 File Offset: 0x000069C4
		public IPAddress RemoteAddress
		{
			get
			{
				return this.m_remoteAddress;
			}
			set
			{
				this.m_remoteAddress = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x000079D0 File Offset: 0x000069D0
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x000079E8 File Offset: 0x000069E8
		public int RemotePort
		{
			get
			{
				return this.m_remotePort;
			}
			set
			{
				if (value < 0 || value > 65535)
				{
					throw SystemInfo.CreateArgumentOutOfRangeException("value", value, string.Concat(new string[]
					{
						"The value specified is less than ",
						0.ToString(NumberFormatInfo.InvariantInfo),
						" or greater than ",
						65535.ToString(NumberFormatInfo.InvariantInfo),
						"."
					}));
				}
				this.m_remotePort = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00007A74 File Offset: 0x00006A74
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00007A8C File Offset: 0x00006A8C
		public int LocalPort
		{
			get
			{
				return this.m_localPort;
			}
			set
			{
				if (value != 0 && (value < 0 || value > 65535))
				{
					throw SystemInfo.CreateArgumentOutOfRangeException("value", value, string.Concat(new string[]
					{
						"The value specified is less than ",
						0.ToString(NumberFormatInfo.InvariantInfo),
						" or greater than ",
						65535.ToString(NumberFormatInfo.InvariantInfo),
						"."
					}));
				}
				this.m_localPort = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00007B20 File Offset: 0x00006B20
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00007B38 File Offset: 0x00006B38
		public Encoding Encoding
		{
			get
			{
				return this.m_encoding;
			}
			set
			{
				this.m_encoding = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00007B44 File Offset: 0x00006B44
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00007B5C File Offset: 0x00006B5C
		protected UdpClient Client
		{
			get
			{
				return this.m_client;
			}
			set
			{
				this.m_client = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00007B68 File Offset: 0x00006B68
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00007B80 File Offset: 0x00006B80
		protected IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.m_remoteEndPoint;
			}
			set
			{
				this.m_remoteEndPoint = value;
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00007B8C File Offset: 0x00006B8C
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.RemoteAddress == null)
			{
				throw new ArgumentNullException("The required property 'Address' was not specified.");
			}
			if (this.RemotePort < 0 || this.RemotePort > 65535)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("this.RemotePort", this.RemotePort, string.Concat(new string[]
				{
					"The RemotePort is less than ",
					0.ToString(NumberFormatInfo.InvariantInfo),
					" or greater than ",
					65535.ToString(NumberFormatInfo.InvariantInfo),
					"."
				}));
			}
			if (this.LocalPort != 0 && (this.LocalPort < 0 || this.LocalPort > 65535))
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("this.LocalPort", this.LocalPort, string.Concat(new string[]
				{
					"The LocalPort is less than ",
					0.ToString(NumberFormatInfo.InvariantInfo),
					" or greater than ",
					65535.ToString(NumberFormatInfo.InvariantInfo),
					"."
				}));
			}
			this.RemoteEndPoint = new IPEndPoint(this.RemoteAddress, this.RemotePort);
			this.InitializeClientConnection();
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00007CF0 File Offset: 0x00006CF0
		protected override void Append(LoggingEvent loggingEvent)
		{
			try
			{
				byte[] bytes = this.m_encoding.GetBytes(base.RenderLoggingEvent(loggingEvent).ToCharArray());
				this.Client.Send(bytes, bytes.Length, this.RemoteEndPoint);
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error(string.Concat(new object[]
				{
					"Unable to send logging event to remote host ",
					this.RemoteAddress.ToString(),
					" on port ",
					this.RemotePort,
					"."
				}), e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00007D98 File Offset: 0x00006D98
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00007DAC File Offset: 0x00006DAC
		protected override void OnClose()
		{
			base.OnClose();
			if (this.Client != null)
			{
				this.Client.Close();
				this.Client = null;
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00007DE4 File Offset: 0x00006DE4
		protected virtual void InitializeClientConnection()
		{
			try
			{
				if (this.LocalPort == 0)
				{
					this.Client = new UdpClient(this.RemoteAddress.AddressFamily);
				}
				else
				{
					this.Client = new UdpClient(this.LocalPort, this.RemoteAddress.AddressFamily);
				}
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error("Could not initialize the UdpClient connection on port " + this.LocalPort.ToString(NumberFormatInfo.InvariantInfo) + ".", e, ErrorCode.GenericFailure);
				this.Client = null;
			}
		}

		// Token: 0x040000CE RID: 206
		private IPAddress m_remoteAddress;

		// Token: 0x040000CF RID: 207
		private int m_remotePort;

		// Token: 0x040000D0 RID: 208
		private IPEndPoint m_remoteEndPoint;

		// Token: 0x040000D1 RID: 209
		private int m_localPort;

		// Token: 0x040000D2 RID: 210
		private UdpClient m_client;

		// Token: 0x040000D3 RID: 211
		private Encoding m_encoding = Encoding.Default;
	}
}
