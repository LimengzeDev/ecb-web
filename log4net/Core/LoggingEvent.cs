using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Principal;
using System.Threading;
using log4net.Repository;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x0200006F RID: 111
	[Serializable]
	public class LoggingEvent : ISerializable
	{
		// Token: 0x06000398 RID: 920 RVA: 0x0000FC04 File Offset: 0x0000EC04
		public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, string loggerName, Level level, object message, Exception exception)
		{
			this.m_callerStackBoundaryDeclaringType = callerStackBoundaryDeclaringType;
			this.m_message = message;
			this.m_repository = repository;
			this.m_thrownException = exception;
			this.m_data.LoggerName = loggerName;
			this.m_data.Level = level;
			this.m_data.TimeStamp = DateTime.Now;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0000FC76 File Offset: 0x0000EC76
		public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, LoggingEventData data, FixFlags fixedData)
		{
			this.m_callerStackBoundaryDeclaringType = callerStackBoundaryDeclaringType;
			this.m_repository = repository;
			this.m_data = data;
			this.m_fixFlags = fixedData;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0000FCB3 File Offset: 0x0000ECB3
		public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, LoggingEventData data) : this(callerStackBoundaryDeclaringType, repository, data, FixFlags.All)
		{
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000FCC6 File Offset: 0x0000ECC6
		public LoggingEvent(LoggingEventData data) : this(null, null, data)
		{
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000FCD4 File Offset: 0x0000ECD4
		protected LoggingEvent(SerializationInfo info, StreamingContext context)
		{
			this.m_data.LoggerName = info.GetString("LoggerName");
			this.m_data.Level = (Level)info.GetValue("Level", typeof(Level));
			this.m_data.Message = info.GetString("Message");
			this.m_data.ThreadName = info.GetString("ThreadName");
			this.m_data.TimeStamp = info.GetDateTime("TimeStamp");
			this.m_data.LocationInfo = (LocationInfo)info.GetValue("LocationInfo", typeof(LocationInfo));
			this.m_data.UserName = info.GetString("UserName");
			this.m_data.ExceptionString = info.GetString("ExceptionString");
			this.m_data.Properties = (PropertiesDictionary)info.GetValue("Properties", typeof(PropertiesDictionary));
			this.m_data.Domain = info.GetString("Domain");
			this.m_data.Identity = info.GetString("Identity");
			this.m_fixFlags = FixFlags.All;
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0000FE2C File Offset: 0x0000EE2C
		public static DateTime StartTime
		{
			get
			{
				return SystemInfo.ProcessStartTime;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0000FE44 File Offset: 0x0000EE44
		public Level Level
		{
			get
			{
				return this.m_data.Level;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600039F RID: 927 RVA: 0x0000FE64 File Offset: 0x0000EE64
		public DateTime TimeStamp
		{
			get
			{
				return this.m_data.TimeStamp;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0000FE84 File Offset: 0x0000EE84
		public string LoggerName
		{
			get
			{
				return this.m_data.LoggerName;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000FEA4 File Offset: 0x0000EEA4
		public LocationInfo LocationInformation
		{
			get
			{
				if (this.m_data.LocationInfo == null && this.m_cacheUpdatable)
				{
					this.m_data.LocationInfo = new LocationInfo(this.m_callerStackBoundaryDeclaringType);
				}
				return this.m_data.LocationInfo;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000FEF8 File Offset: 0x0000EEF8
		public object MessageObject
		{
			get
			{
				return this.m_message;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0000FF10 File Offset: 0x0000EF10
		public Exception ExceptionObject
		{
			get
			{
				return this.m_thrownException;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0000FF28 File Offset: 0x0000EF28
		public ILoggerRepository Repository
		{
			get
			{
				return this.m_repository;
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000FF40 File Offset: 0x0000EF40
		internal void EnsureRepository(ILoggerRepository repository)
		{
			if (repository != null)
			{
				this.m_repository = repository;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0000FF60 File Offset: 0x0000EF60
		public string RenderedMessage
		{
			get
			{
				if (this.m_data.Message == null && this.m_cacheUpdatable)
				{
					if (this.m_message == null)
					{
						this.m_data.Message = "";
					}
					else if (this.m_message is string)
					{
						this.m_data.Message = (this.m_message as string);
					}
					else if (this.m_repository != null)
					{
						this.m_data.Message = this.m_repository.RendererMap.FindAndRender(this.m_message);
					}
					else
					{
						this.m_data.Message = this.m_message.ToString();
					}
				}
				return this.m_data.Message;
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00010040 File Offset: 0x0000F040
		public void WriteRenderedMessage(TextWriter writer)
		{
			if (this.m_data.Message != null)
			{
				writer.Write(this.m_data.Message);
			}
			else if (this.m_message != null)
			{
				if (this.m_message is string)
				{
					writer.Write(this.m_message as string);
				}
				else if (this.m_repository != null)
				{
					this.m_repository.RendererMap.FindAndRender(this.m_message, writer);
				}
				else
				{
					writer.Write(this.m_message.ToString());
				}
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x000100F0 File Offset: 0x0000F0F0
		public string ThreadName
		{
			get
			{
				if (this.m_data.ThreadName == null && this.m_cacheUpdatable)
				{
					this.m_data.ThreadName = Thread.CurrentThread.Name;
					if (this.m_data.ThreadName == null || this.m_data.ThreadName.Length == 0)
					{
						try
						{
							this.m_data.ThreadName = SystemInfo.CurrentThreadId.ToString(NumberFormatInfo.InvariantInfo);
						}
						catch (SecurityException)
						{
							LogLog.Debug(LoggingEvent.declaringType, "Security exception while trying to get current thread ID. Error Ignored. Empty thread name.");
							this.m_data.ThreadName = Thread.CurrentThread.GetHashCode().ToString(CultureInfo.InvariantCulture);
						}
					}
				}
				return this.m_data.ThreadName;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x000101DC File Offset: 0x0000F1DC
		public string UserName
		{
			get
			{
				if (this.m_data.UserName == null && this.m_cacheUpdatable)
				{
					try
					{
						WindowsIdentity current = WindowsIdentity.GetCurrent();
						if (current != null && current.Name != null)
						{
							this.m_data.UserName = current.Name;
						}
						else
						{
							this.m_data.UserName = "";
						}
					}
					catch (SecurityException)
					{
						LogLog.Debug(LoggingEvent.declaringType, "Security exception while trying to get current windows identity. Error Ignored. Empty user name.");
						this.m_data.UserName = "";
					}
				}
				return this.m_data.UserName;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00010294 File Offset: 0x0000F294
		public string Identity
		{
			get
			{
				if (this.m_data.Identity == null && this.m_cacheUpdatable)
				{
					try
					{
						if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null && Thread.CurrentPrincipal.Identity.Name != null)
						{
							this.m_data.Identity = Thread.CurrentPrincipal.Identity.Name;
						}
						else
						{
							this.m_data.Identity = "";
						}
					}
					catch (ObjectDisposedException)
					{
						LogLog.Debug(LoggingEvent.declaringType, "Object disposed exception while trying to get current thread principal. Error Ignored. Empty identity name.");
						this.m_data.Identity = "";
					}
					catch (SecurityException)
					{
						LogLog.Debug(LoggingEvent.declaringType, "Security exception while trying to get current thread principal. Error Ignored. Empty identity name.");
						this.m_data.Identity = "";
					}
				}
				return this.m_data.Identity;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060003AB RID: 939 RVA: 0x0001039C File Offset: 0x0000F39C
		public string Domain
		{
			get
			{
				if (this.m_data.Domain == null && this.m_cacheUpdatable)
				{
					this.m_data.Domain = SystemInfo.ApplicationFriendlyName;
				}
				return this.m_data.Domain;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060003AC RID: 940 RVA: 0x000103EC File Offset: 0x0000F3EC
		public PropertiesDictionary Properties
		{
			get
			{
				PropertiesDictionary result;
				if (this.m_data.Properties != null)
				{
					result = this.m_data.Properties;
				}
				else
				{
					if (this.m_eventProperties == null)
					{
						this.m_eventProperties = new PropertiesDictionary();
					}
					result = this.m_eventProperties;
				}
				return result;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00010444 File Offset: 0x0000F444
		// (set) Token: 0x060003AE RID: 942 RVA: 0x0001045C File Offset: 0x0000F45C
		public FixFlags Fix
		{
			get
			{
				return this.m_fixFlags;
			}
			set
			{
				this.FixVolatileData(value);
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00010468 File Offset: 0x0000F468
		[SecurityCritical]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("LoggerName", this.m_data.LoggerName);
			info.AddValue("Level", this.m_data.Level);
			info.AddValue("Message", this.m_data.Message);
			info.AddValue("ThreadName", this.m_data.ThreadName);
			info.AddValue("TimeStamp", this.m_data.TimeStamp);
			info.AddValue("LocationInfo", this.m_data.LocationInfo);
			info.AddValue("UserName", this.m_data.UserName);
			info.AddValue("ExceptionString", this.m_data.ExceptionString);
			info.AddValue("Properties", this.m_data.Properties);
			info.AddValue("Domain", this.m_data.Domain);
			info.AddValue("Identity", this.m_data.Identity);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00010574 File Offset: 0x0000F574
		public LoggingEventData GetLoggingEventData()
		{
			return this.GetLoggingEventData(FixFlags.Partial);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00010594 File Offset: 0x0000F594
		public LoggingEventData GetLoggingEventData(FixFlags fixFlags)
		{
			this.Fix = fixFlags;
			return this.m_data;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x000105B4 File Offset: 0x0000F5B4
		[Obsolete("Use GetExceptionString instead")]
		public string GetExceptionStrRep()
		{
			return this.GetExceptionString();
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x000105CC File Offset: 0x0000F5CC
		public string GetExceptionString()
		{
			if (this.m_data.ExceptionString == null && this.m_cacheUpdatable)
			{
				if (this.m_thrownException != null)
				{
					if (this.m_repository != null)
					{
						this.m_data.ExceptionString = this.m_repository.RendererMap.FindAndRender(this.m_thrownException);
					}
					else
					{
						this.m_data.ExceptionString = this.m_thrownException.ToString();
					}
				}
				else
				{
					this.m_data.ExceptionString = "";
				}
			}
			return this.m_data.ExceptionString;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00010676 File Offset: 0x0000F676
		[Obsolete("Use Fix property")]
		public void FixVolatileData()
		{
			this.Fix = FixFlags.All;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00010688 File Offset: 0x0000F688
		[Obsolete("Use Fix property")]
		public void FixVolatileData(bool fastButLoose)
		{
			if (fastButLoose)
			{
				this.Fix = FixFlags.Partial;
			}
			else
			{
				this.Fix = FixFlags.All;
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000106BC File Offset: 0x0000F6BC
		protected void FixVolatileData(FixFlags flags)
		{
			object obj = null;
			this.m_cacheUpdatable = true;
			FixFlags fixFlags = (flags ^ this.m_fixFlags) & flags;
			if (fixFlags > FixFlags.None)
			{
				if ((fixFlags & FixFlags.Message) != FixFlags.None)
				{
					obj = this.RenderedMessage;
					this.m_fixFlags |= FixFlags.Message;
				}
				if ((fixFlags & FixFlags.ThreadName) != FixFlags.None)
				{
					obj = this.ThreadName;
					this.m_fixFlags |= FixFlags.ThreadName;
				}
				if ((fixFlags & FixFlags.LocationInfo) != FixFlags.None)
				{
					obj = this.LocationInformation;
					this.m_fixFlags |= FixFlags.LocationInfo;
				}
				if ((fixFlags & FixFlags.UserName) != FixFlags.None)
				{
					obj = this.UserName;
					this.m_fixFlags |= FixFlags.UserName;
				}
				if ((fixFlags & FixFlags.Domain) != FixFlags.None)
				{
					obj = this.Domain;
					this.m_fixFlags |= FixFlags.Domain;
				}
				if ((fixFlags & FixFlags.Identity) != FixFlags.None)
				{
					obj = this.Identity;
					this.m_fixFlags |= FixFlags.Identity;
				}
				if ((fixFlags & FixFlags.Exception) != FixFlags.None)
				{
					obj = this.GetExceptionString();
					this.m_fixFlags |= FixFlags.Exception;
				}
				if ((fixFlags & FixFlags.Properties) != FixFlags.None)
				{
					this.CacheProperties();
					this.m_fixFlags |= FixFlags.Properties;
				}
			}
			if (obj != null)
			{
			}
			this.m_cacheUpdatable = false;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00010828 File Offset: 0x0000F828
		private void CreateCompositeProperties()
		{
			this.m_compositeProperties = new CompositeProperties();
			if (this.m_eventProperties != null)
			{
				this.m_compositeProperties.Add(this.m_eventProperties);
			}
			PropertiesDictionary properties = LogicalThreadContext.Properties.GetProperties(false);
			if (properties != null)
			{
				this.m_compositeProperties.Add(properties);
			}
			PropertiesDictionary properties2 = ThreadContext.Properties.GetProperties(false);
			if (properties2 != null)
			{
				this.m_compositeProperties.Add(properties2);
			}
			PropertiesDictionary propertiesDictionary = new PropertiesDictionary();
			propertiesDictionary["log4net:UserName"] = this.UserName;
			propertiesDictionary["log4net:Identity"] = this.Identity;
			this.m_compositeProperties.Add(propertiesDictionary);
			this.m_compositeProperties.Add(GlobalContext.Properties.GetReadOnlyProperties());
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x000108F8 File Offset: 0x0000F8F8
		private void CacheProperties()
		{
			if (this.m_data.Properties == null && this.m_cacheUpdatable)
			{
				if (this.m_compositeProperties == null)
				{
					this.CreateCompositeProperties();
				}
				PropertiesDictionary propertiesDictionary = this.m_compositeProperties.Flatten();
				PropertiesDictionary propertiesDictionary2 = new PropertiesDictionary();
				foreach (object obj in ((IEnumerable)propertiesDictionary))
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = dictionaryEntry.Key as string;
					if (text != null)
					{
						object obj2 = dictionaryEntry.Value;
						IFixingRequired fixingRequired = obj2 as IFixingRequired;
						if (fixingRequired != null)
						{
							obj2 = fixingRequired.GetFixedObject();
						}
						if (obj2 != null)
						{
							propertiesDictionary2[text] = obj2;
						}
					}
				}
				this.m_data.Properties = propertiesDictionary2;
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00010A14 File Offset: 0x0000FA14
		public object LookupProperty(string key)
		{
			object result;
			if (this.m_data.Properties != null)
			{
				result = this.m_data.Properties[key];
			}
			else
			{
				if (this.m_compositeProperties == null)
				{
					this.CreateCompositeProperties();
				}
				result = this.m_compositeProperties[key];
			}
			return result;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00010A74 File Offset: 0x0000FA74
		public PropertiesDictionary GetProperties()
		{
			PropertiesDictionary result;
			if (this.m_data.Properties != null)
			{
				result = this.m_data.Properties;
			}
			else
			{
				if (this.m_compositeProperties == null)
				{
					this.CreateCompositeProperties();
				}
				result = this.m_compositeProperties.Flatten();
			}
			return result;
		}

		// Token: 0x040001B2 RID: 434
		public const string HostNameProperty = "log4net:HostName";

		// Token: 0x040001B3 RID: 435
		public const string IdentityProperty = "log4net:Identity";

		// Token: 0x040001B4 RID: 436
		public const string UserNameProperty = "log4net:UserName";

		// Token: 0x040001B5 RID: 437
		private static readonly Type declaringType = typeof(LoggingEvent);

		// Token: 0x040001B6 RID: 438
		private LoggingEventData m_data;

		// Token: 0x040001B7 RID: 439
		private CompositeProperties m_compositeProperties;

		// Token: 0x040001B8 RID: 440
		private PropertiesDictionary m_eventProperties;

		// Token: 0x040001B9 RID: 441
		private readonly Type m_callerStackBoundaryDeclaringType;

		// Token: 0x040001BA RID: 442
		private readonly object m_message;

		// Token: 0x040001BB RID: 443
		private readonly Exception m_thrownException;

		// Token: 0x040001BC RID: 444
		private ILoggerRepository m_repository = null;

		// Token: 0x040001BD RID: 445
		private FixFlags m_fixFlags = FixFlags.None;

		// Token: 0x040001BE RID: 446
		private bool m_cacheUpdatable = true;
	}
}
