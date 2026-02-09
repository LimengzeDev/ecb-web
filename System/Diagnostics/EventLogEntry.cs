using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004CB RID: 1227
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	[Serializable]
	public sealed class EventLogEntry : Component, ISerializable
	{
		// Token: 0x06002E41 RID: 11841 RVA: 0x000D09E9 File Offset: 0x000CEBE9
		internal EventLogEntry(byte[] buf, int offset, EventLogInternal log)
		{
			this.dataBuf = buf;
			this.bufOffset = offset;
			this.owner = log;
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002E42 RID: 11842 RVA: 0x000D0A0C File Offset: 0x000CEC0C
		private EventLogEntry(SerializationInfo info, StreamingContext context)
		{
			this.dataBuf = (byte[])info.GetValue("DataBuffer", typeof(byte[]));
			string @string = info.GetString("LogName");
			string string2 = info.GetString("MachineName");
			this.owner = new EventLogInternal(@string, string2, "");
			GC.SuppressFinalize(this);
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06002E43 RID: 11843 RVA: 0x000D0A70 File Offset: 0x000CEC70
		[MonitoringDescription("LogEntryMachineName")]
		public string MachineName
		{
			get
			{
				int num = this.bufOffset + 56;
				while (this.CharFrom(this.dataBuf, num) != '\0')
				{
					num += 2;
				}
				num += 2;
				char value = this.CharFrom(this.dataBuf, num);
				StringBuilder stringBuilder = new StringBuilder();
				while (value != '\0')
				{
					stringBuilder.Append(value);
					num += 2;
					value = this.CharFrom(this.dataBuf, num);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06002E44 RID: 11844 RVA: 0x000D0ADC File Offset: 0x000CECDC
		[MonitoringDescription("LogEntryData")]
		public byte[] Data
		{
			get
			{
				int num = this.IntFrom(this.dataBuf, this.bufOffset + 48);
				byte[] array = new byte[num];
				Array.Copy(this.dataBuf, this.bufOffset + this.IntFrom(this.dataBuf, this.bufOffset + 52), array, 0, num);
				return array;
			}
		}

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06002E45 RID: 11845 RVA: 0x000D0B31 File Offset: 0x000CED31
		[MonitoringDescription("LogEntryIndex")]
		public int Index
		{
			get
			{
				return this.IntFrom(this.dataBuf, this.bufOffset + 8);
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06002E46 RID: 11846 RVA: 0x000D0B48 File Offset: 0x000CED48
		[MonitoringDescription("LogEntryCategory")]
		public string Category
		{
			get
			{
				if (this.category == null)
				{
					string messageLibraryNames = this.GetMessageLibraryNames("CategoryMessageFile");
					string text = this.owner.FormatMessageWrapper(messageLibraryNames, (uint)this.CategoryNumber, null);
					if (text == null)
					{
						this.category = "(" + this.CategoryNumber.ToString(CultureInfo.CurrentCulture) + ")";
					}
					else
					{
						this.category = text;
					}
				}
				return this.category;
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06002E47 RID: 11847 RVA: 0x000D0BB7 File Offset: 0x000CEDB7
		[MonitoringDescription("LogEntryCategoryNumber")]
		public short CategoryNumber
		{
			get
			{
				return this.ShortFrom(this.dataBuf, this.bufOffset + 28);
			}
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06002E48 RID: 11848 RVA: 0x000D0BCE File Offset: 0x000CEDCE
		[MonitoringDescription("LogEntryEventID")]
		[Obsolete("This property has been deprecated.  Please use System.Diagnostics.EventLogEntry.InstanceId instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		public int EventID
		{
			get
			{
				return this.IntFrom(this.dataBuf, this.bufOffset + 20) & 1073741823;
			}
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06002E49 RID: 11849 RVA: 0x000D0BEB File Offset: 0x000CEDEB
		[MonitoringDescription("LogEntryEntryType")]
		public EventLogEntryType EntryType
		{
			get
			{
				return (EventLogEntryType)this.ShortFrom(this.dataBuf, this.bufOffset + 24);
			}
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06002E4A RID: 11850 RVA: 0x000D0C04 File Offset: 0x000CEE04
		[MonitoringDescription("LogEntryMessage")]
		[Editor("System.ComponentModel.Design.BinaryEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public string Message
		{
			get
			{
				if (this.message == null)
				{
					string messageLibraryNames = this.GetMessageLibraryNames("EventMessageFile");
					int num = this.IntFrom(this.dataBuf, this.bufOffset + 20);
					string text = this.owner.FormatMessageWrapper(messageLibraryNames, (uint)num, this.ReplacementStrings);
					if (text == null)
					{
						StringBuilder stringBuilder = new StringBuilder(SR.GetString("MessageNotFormatted", new object[]
						{
							num,
							this.Source
						}));
						string[] replacementStrings = this.ReplacementStrings;
						for (int i = 0; i < replacementStrings.Length; i++)
						{
							if (i != 0)
							{
								stringBuilder.Append(", ");
							}
							stringBuilder.Append("'");
							stringBuilder.Append(replacementStrings[i]);
							stringBuilder.Append("'");
						}
						text = stringBuilder.ToString();
					}
					else
					{
						text = this.ReplaceMessageParameters(text, this.ReplacementStrings);
					}
					this.message = text;
				}
				return this.message;
			}
		}

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06002E4B RID: 11851 RVA: 0x000D0CF4 File Offset: 0x000CEEF4
		[MonitoringDescription("LogEntrySource")]
		public string Source
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = this.bufOffset + 56;
				for (char value = this.CharFrom(this.dataBuf, num); value != '\0'; value = this.CharFrom(this.dataBuf, num))
				{
					stringBuilder.Append(value);
					num += 2;
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06002E4C RID: 11852 RVA: 0x000D0D44 File Offset: 0x000CEF44
		[MonitoringDescription("LogEntryReplacementStrings")]
		public string[] ReplacementStrings
		{
			get
			{
				string[] array = new string[(int)this.ShortFrom(this.dataBuf, this.bufOffset + 26)];
				int i = 0;
				int num = this.bufOffset + this.IntFrom(this.dataBuf, this.bufOffset + 36);
				StringBuilder stringBuilder = new StringBuilder();
				while (i < array.Length)
				{
					char c = this.CharFrom(this.dataBuf, num);
					if (c != '\0')
					{
						stringBuilder.Append(c);
					}
					else
					{
						array[i] = stringBuilder.ToString();
						i++;
						stringBuilder = new StringBuilder();
					}
					num += 2;
				}
				return array;
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06002E4D RID: 11853 RVA: 0x000D0DCF File Offset: 0x000CEFCF
		[MonitoringDescription("LogEntryResourceId")]
		[ComVisible(false)]
		public long InstanceId
		{
			get
			{
				return (long)((ulong)this.IntFrom(this.dataBuf, this.bufOffset + 20));
			}
		}

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06002E4E RID: 11854 RVA: 0x000D0DE8 File Offset: 0x000CEFE8
		[MonitoringDescription("LogEntryTimeGenerated")]
		public DateTime TimeGenerated
		{
			get
			{
				return EventLogEntry.beginningOfTime.AddSeconds((double)this.IntFrom(this.dataBuf, this.bufOffset + 12)).ToLocalTime();
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06002E4F RID: 11855 RVA: 0x000D0E20 File Offset: 0x000CF020
		[MonitoringDescription("LogEntryTimeWritten")]
		public DateTime TimeWritten
		{
			get
			{
				return EventLogEntry.beginningOfTime.AddSeconds((double)this.IntFrom(this.dataBuf, this.bufOffset + 16)).ToLocalTime();
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06002E50 RID: 11856 RVA: 0x000D0E58 File Offset: 0x000CF058
		[MonitoringDescription("LogEntryUserName")]
		public string UserName
		{
			get
			{
				int num = this.IntFrom(this.dataBuf, this.bufOffset + 40);
				if (num == 0)
				{
					return null;
				}
				byte[] array = new byte[num];
				Array.Copy(this.dataBuf, this.bufOffset + this.IntFrom(this.dataBuf, this.bufOffset + 44), array, 0, array.Length);
				int capacity = 256;
				int capacity2 = 256;
				int num2 = 0;
				StringBuilder stringBuilder = new StringBuilder(capacity);
				StringBuilder stringBuilder2 = new StringBuilder(capacity2);
				StringBuilder stringBuilder3 = new StringBuilder();
				if (UnsafeNativeMethods.LookupAccountSid(this.MachineName, array, stringBuilder, ref capacity, stringBuilder2, ref capacity2, ref num2) != 0)
				{
					stringBuilder3.Append(stringBuilder2.ToString());
					stringBuilder3.Append("\\");
					stringBuilder3.Append(stringBuilder.ToString());
				}
				return stringBuilder3.ToString();
			}
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x000D0F23 File Offset: 0x000CF123
		private char CharFrom(byte[] buf, int offset)
		{
			return (char)this.ShortFrom(buf, offset);
		}

		// Token: 0x06002E52 RID: 11858 RVA: 0x000D0F30 File Offset: 0x000CF130
		public bool Equals(EventLogEntry otherEntry)
		{
			if (otherEntry == null)
			{
				return false;
			}
			int num = this.IntFrom(this.dataBuf, this.bufOffset);
			int num2 = this.IntFrom(otherEntry.dataBuf, otherEntry.bufOffset);
			if (num != num2)
			{
				return false;
			}
			int num3 = this.bufOffset;
			int num4 = this.bufOffset + num;
			int num5 = otherEntry.bufOffset;
			int i = num3;
			while (i < num4)
			{
				if (this.dataBuf[i] != otherEntry.dataBuf[num5])
				{
					return false;
				}
				i++;
				num5++;
			}
			return true;
		}

		// Token: 0x06002E53 RID: 11859 RVA: 0x000D0FB3 File Offset: 0x000CF1B3
		private int IntFrom(byte[] buf, int offset)
		{
			return (-16777216 & (int)buf[offset + 3] << 24) | (16711680 & (int)buf[offset + 2] << 16) | (65280 & (int)buf[offset + 1] << 8) | (int)(byte.MaxValue & buf[offset]);
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x000D0FEC File Offset: 0x000CF1EC
		internal string ReplaceMessageParameters(string msg, string[] insertionStrings)
		{
			int i = msg.IndexOf('%');
			if (i < 0)
			{
				return msg;
			}
			int num = 0;
			int length = msg.Length;
			StringBuilder stringBuilder = new StringBuilder();
			string messageLibraryNames = this.GetMessageLibraryNames("ParameterMessageFile");
			while (i >= 0)
			{
				string text = null;
				int num2 = i + 1;
				while (num2 < length && char.IsDigit(msg, num2))
				{
					num2++;
				}
				uint num3 = 0U;
				if (num2 != i + 1)
				{
					uint.TryParse(msg.Substring(i + 1, num2 - i - 1), out num3);
				}
				if (num3 != 0U)
				{
					text = this.owner.FormatMessageWrapper(messageLibraryNames, num3, insertionStrings);
				}
				if (text != null)
				{
					if (i > num)
					{
						stringBuilder.Append(msg, num, i - num);
					}
					stringBuilder.Append(text);
					num = num2;
				}
				i = msg.IndexOf('%', i + 1);
			}
			if (length - num > 0)
			{
				stringBuilder.Append(msg, num, length - num);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x000D10CC File Offset: 0x000CF2CC
		private static RegistryKey GetSourceRegKey(string logName, string source, string machineName)
		{
			RegistryKey registryKey = null;
			RegistryKey registryKey2 = null;
			RegistryKey result;
			try
			{
				registryKey = EventLog.GetEventLogRegKey(machineName, false);
				if (registryKey == null)
				{
					result = null;
				}
				else
				{
					if (logName == null)
					{
						registryKey2 = registryKey.OpenSubKey("Application", false);
					}
					else
					{
						registryKey2 = registryKey.OpenSubKey(logName, false);
					}
					if (registryKey2 == null)
					{
						result = null;
					}
					else
					{
						result = registryKey2.OpenSubKey(source, false);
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
			}
			return result;
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x000D1140 File Offset: 0x000CF340
		private string GetMessageLibraryNames(string libRegKey)
		{
			string text = null;
			RegistryKey registryKey = null;
			try
			{
				registryKey = EventLogEntry.GetSourceRegKey(this.owner.Log, this.Source, this.owner.MachineName);
				if (registryKey != null)
				{
					text = (string)registryKey.GetValue(libRegKey);
				}
			}
			finally
			{
				if (registryKey != null)
				{
					registryKey.Close();
				}
			}
			if (text == null)
			{
				return null;
			}
			if (!(this.owner.MachineName != "."))
			{
				return text;
			}
			string[] array = text.Split(new char[]
			{
				';'
			});
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Length >= 2 && array[i][1] == ':')
				{
					stringBuilder.Append("\\\\");
					stringBuilder.Append(this.owner.MachineName);
					stringBuilder.Append("\\");
					stringBuilder.Append(array[i][0]);
					stringBuilder.Append("$");
					stringBuilder.Append(array[i], 2, array[i].Length - 2);
					stringBuilder.Append(';');
				}
			}
			if (stringBuilder.Length == 0)
			{
				return null;
			}
			return stringBuilder.ToString(0, stringBuilder.Length - 1);
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x000D128C File Offset: 0x000CF48C
		private short ShortFrom(byte[] buf, int offset)
		{
			return (short)((65280 & (int)buf[offset + 1] << 8) | (int)(byte.MaxValue & buf[offset]));
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x000D12A8 File Offset: 0x000CF4A8
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			int num = this.IntFrom(this.dataBuf, this.bufOffset);
			byte[] array = new byte[num];
			Array.Copy(this.dataBuf, this.bufOffset, array, 0, num);
			info.AddValue("DataBuffer", array, typeof(byte[]));
			info.AddValue("LogName", this.owner.Log);
			info.AddValue("MachineName", this.owner.MachineName);
		}

		// Token: 0x04002745 RID: 10053
		internal byte[] dataBuf;

		// Token: 0x04002746 RID: 10054
		internal int bufOffset;

		// Token: 0x04002747 RID: 10055
		private EventLogInternal owner;

		// Token: 0x04002748 RID: 10056
		private string category;

		// Token: 0x04002749 RID: 10057
		private string message;

		// Token: 0x0400274A RID: 10058
		private static readonly DateTime beginningOfTime = new DateTime(1970, 1, 1, 0, 0, 0);

		// Token: 0x0400274B RID: 10059
		private const int OFFSETFIXUP = 56;

		// Token: 0x0200087A RID: 2170
		private static class FieldOffsets
		{
			// Token: 0x0400370F RID: 14095
			internal const int LENGTH = 0;

			// Token: 0x04003710 RID: 14096
			internal const int RESERVED = 4;

			// Token: 0x04003711 RID: 14097
			internal const int RECORDNUMBER = 8;

			// Token: 0x04003712 RID: 14098
			internal const int TIMEGENERATED = 12;

			// Token: 0x04003713 RID: 14099
			internal const int TIMEWRITTEN = 16;

			// Token: 0x04003714 RID: 14100
			internal const int EVENTID = 20;

			// Token: 0x04003715 RID: 14101
			internal const int EVENTTYPE = 24;

			// Token: 0x04003716 RID: 14102
			internal const int NUMSTRINGS = 26;

			// Token: 0x04003717 RID: 14103
			internal const int EVENTCATEGORY = 28;

			// Token: 0x04003718 RID: 14104
			internal const int RESERVEDFLAGS = 30;

			// Token: 0x04003719 RID: 14105
			internal const int CLOSINGRECORDNUMBER = 32;

			// Token: 0x0400371A RID: 14106
			internal const int STRINGOFFSET = 36;

			// Token: 0x0400371B RID: 14107
			internal const int USERSIDLENGTH = 40;

			// Token: 0x0400371C RID: 14108
			internal const int USERSIDOFFSET = 44;

			// Token: 0x0400371D RID: 14109
			internal const int DATALENGTH = 48;

			// Token: 0x0400371E RID: 14110
			internal const int DATAOFFSET = 52;

			// Token: 0x0400371F RID: 14111
			internal const int RAWDATA = 56;
		}
	}
}
