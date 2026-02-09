using System;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002BF RID: 703
	public class SupBookRecord : StandardRecord
	{
		// Token: 0x06001AAB RID: 6827 RVA: 0x0005DE98 File Offset: 0x0005C098
		public static SupBookRecord CreateInternalReferences(short numberOfSheets)
		{
			return new SupBookRecord(false, numberOfSheets);
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x0005DEA1 File Offset: 0x0005C0A1
		public static SupBookRecord CreateAddInFunctions()
		{
			return new SupBookRecord(true, 1);
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x0005DEAA File Offset: 0x0005C0AA
		public static SupBookRecord CreateExternalReferences(string url, string[] sheetNames)
		{
			return new SupBookRecord(url, sheetNames);
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x0005DEB3 File Offset: 0x0005C0B3
		private SupBookRecord(bool IsAddInFuncs, short numberOfSheets)
		{
			this.field_1_number_of_sheets = numberOfSheets;
			this.field_2_encoded_url = null;
			this.field_3_sheet_names = null;
			this._isAddInFunctions = IsAddInFuncs;
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x0005DED7 File Offset: 0x0005C0D7
		public SupBookRecord(string url, string[] sheetNames)
		{
			this.field_1_number_of_sheets = (short)sheetNames.Length;
			this.field_2_encoded_url = url;
			this.field_3_sheet_names = sheetNames;
			this._isAddInFunctions = false;
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x0005DF00 File Offset: 0x0005C100
		public SupBookRecord(RecordInputStream in1)
		{
			int remaining = in1.Remaining;
			this.field_1_number_of_sheets = in1.ReadShort();
			if (remaining > 4)
			{
				this._isAddInFunctions = false;
				this.field_2_encoded_url = in1.ReadString();
				string[] array = new string[(int)this.field_1_number_of_sheets];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = in1.ReadString();
				}
				this.field_3_sheet_names = array;
				return;
			}
			this.field_2_encoded_url = null;
			this.field_3_sheet_names = null;
			short num = in1.ReadShort();
			if (num == 1025)
			{
				this._isAddInFunctions = false;
				return;
			}
			if (num != 14849)
			{
				throw new Exception("invalid EXTERNALBOOK code (" + StringUtil.ToHexString(num) + ")");
			}
			this._isAddInFunctions = true;
			if (this.field_1_number_of_sheets != 1)
			{
				throw new Exception("Expected 0x0001 for number of sheets field in 'Add-In Functions' but got (" + this.field_1_number_of_sheets + ")");
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001AB1 RID: 6833 RVA: 0x0005DFE0 File Offset: 0x0005C1E0
		public bool IsExternalReferences
		{
			get
			{
				return this.field_3_sheet_names != null;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001AB2 RID: 6834 RVA: 0x0005DFEE File Offset: 0x0005C1EE
		public bool IsInternalReferences
		{
			get
			{
				return this.field_3_sheet_names == null && !this._isAddInFunctions;
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001AB3 RID: 6835 RVA: 0x0005E003 File Offset: 0x0005C203
		public bool IsAddInFunctions
		{
			get
			{
				return this.field_3_sheet_names == null && this._isAddInFunctions;
			}
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x0005E018 File Offset: 0x0005C218
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SUPBOOK ");
			if (this.IsExternalReferences)
			{
				stringBuilder.Append("External References]\n");
				stringBuilder.Append(" .url     = ").Append(this.field_2_encoded_url).Append("\n");
				stringBuilder.Append(" .nSheets = ").Append(this.field_1_number_of_sheets).Append("\n");
				foreach (string value in this.field_3_sheet_names)
				{
					stringBuilder.Append("    .name = ").Append(value).Append("\n");
				}
				stringBuilder.Append("[/SUPBOOK");
			}
			else if (this._isAddInFunctions)
			{
				stringBuilder.Append("Add-In Functions");
			}
			else
			{
				stringBuilder.Append("Internal References ");
				stringBuilder.Append(" nSheets= ").Append(this.field_1_number_of_sheets);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001AB5 RID: 6837 RVA: 0x0005E114 File Offset: 0x0005C314
		protected override int DataSize
		{
			get
			{
				if (!this.IsExternalReferences)
				{
					return 4;
				}
				int num = 2;
				num += StringUtil.GetEncodedSize(this.field_2_encoded_url);
				for (int i = 0; i < this.field_3_sheet_names.Length; i++)
				{
					num += StringUtil.GetEncodedSize(this.field_3_sheet_names[i]);
				}
				return num;
			}
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x0005E160 File Offset: 0x0005C360
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_number_of_sheets);
			if (this.IsExternalReferences)
			{
				StringUtil.WriteUnicodeString(out1, this.field_2_encoded_url);
				for (int i = 0; i < this.field_3_sheet_names.Length; i++)
				{
					StringUtil.WriteUnicodeString(out1, this.field_3_sheet_names[i]);
				}
				return;
			}
			int v = this._isAddInFunctions ? 14849 : 1025;
			out1.WriteShort(v);
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x0005E1CB File Offset: 0x0005C3CB
		// (set) Token: 0x06001AB8 RID: 6840 RVA: 0x0005E1D3 File Offset: 0x0005C3D3
		public short NumberOfSheets
		{
			get
			{
				return this.field_1_number_of_sheets;
			}
			set
			{
				this.field_1_number_of_sheets = value;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x0005E1DC File Offset: 0x0005C3DC
		public override short Sid
		{
			get
			{
				return 430;
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x0005E1E4 File Offset: 0x0005C3E4
		// (set) Token: 0x06001ABB RID: 6843 RVA: 0x0005E22C File Offset: 0x0005C42C
		public string URL
		{
			get
			{
				string text = this.field_2_encoded_url;
				switch (text[0])
				{
				case '\0':
					return text.Substring(1);
				case '\u0001':
					return SupBookRecord.DecodeFileName(text);
				case '\u0002':
					return text.Substring(1);
				default:
					return text;
				}
			}
			set
			{
				this.field_2_encoded_url = this.field_2_encoded_url.Substring(0, 1) + value;
			}
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x0005E248 File Offset: 0x0005C448
		private static string DecodeFileName(string encodedUrl)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 1; i < encodedUrl.Length; i++)
			{
				char value = encodedUrl[i];
				switch (value)
				{
				case '\u0001':
				{
					char c = encodedUrl[++i];
					if (c == '@')
					{
						stringBuilder.Append("\\\\");
					}
					else
					{
						stringBuilder.Append(c).Append(":");
					}
					break;
				}
				case '\u0002':
					stringBuilder.Append(SupBookRecord.PATH_SEPERATOR);
					break;
				case '\u0003':
					stringBuilder.Append(SupBookRecord.PATH_SEPERATOR);
					break;
				case '\u0004':
					stringBuilder.Append("..").Append(SupBookRecord.PATH_SEPERATOR);
					break;
				case '\u0005':
					SupBookRecord.logger.Log(5, "Found unexpected key: ChLongVolume - IGNORING");
					break;
				case '\u0006':
				case '\a':
				case '\b':
					SupBookRecord.logger.Log(5, "EXCEL.EXE path unkown - using this directoy instead: .");
					stringBuilder.Append(".").Append(SupBookRecord.PATH_SEPERATOR);
					break;
				default:
					stringBuilder.Append(value);
					break;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x0005E35D File Offset: 0x0005C55D
		public string[] SheetNames
		{
			get
			{
				return (string[])this.field_3_sheet_names.Clone();
			}
		}

		// Token: 0x04000F7A RID: 3962
		public const short sid = 430;

		// Token: 0x04000F7B RID: 3963
		private const short SMALL_RECORD_SIZE = 4;

		// Token: 0x04000F7C RID: 3964
		private const short TAG_INTERNAL_REFERENCES = 1025;

		// Token: 0x04000F7D RID: 3965
		private const short TAG_ADD_IN_FUNCTIONS = 14849;

		// Token: 0x04000F7E RID: 3966
		public const char CH_VOLUME = '\u0001';

		// Token: 0x04000F7F RID: 3967
		public const char CH_SAME_VOLUME = '\u0002';

		// Token: 0x04000F80 RID: 3968
		public const char CH_DOWN_DIR = '\u0003';

		// Token: 0x04000F81 RID: 3969
		public const char CH_UP_DIR = '\u0004';

		// Token: 0x04000F82 RID: 3970
		public const char CH_LONG_VOLUME = '\u0005';

		// Token: 0x04000F83 RID: 3971
		public const char CH_STARTUP_DIR = '\u0006';

		// Token: 0x04000F84 RID: 3972
		public const char CH_ALT_STARTUP_DIR = '\a';

		// Token: 0x04000F85 RID: 3973
		public const char CH_LIB_DIR = '\b';

		// Token: 0x04000F86 RID: 3974
		private static POILogger logger = POILogFactory.GetLogger(typeof(SupBookRecord));

		// Token: 0x04000F87 RID: 3975
		private short field_1_number_of_sheets;

		// Token: 0x04000F88 RID: 3976
		private string field_2_encoded_url;

		// Token: 0x04000F89 RID: 3977
		private string[] field_3_sheet_names;

		// Token: 0x04000F8A RID: 3978
		private bool _isAddInFunctions;

		// Token: 0x04000F8B RID: 3979
		public static readonly char PATH_SEPERATOR = Path.DirectorySeparatorChar;
	}
}
