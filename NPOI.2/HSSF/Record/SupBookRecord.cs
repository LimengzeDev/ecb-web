using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000073 RID: 115
	public class SupBookRecord : StandardRecord
	{
		// Token: 0x0600038D RID: 909 RVA: 0x00008FC9 File Offset: 0x000071C9
		public static SupBookRecord CreateInternalReferences(short numberOfSheets)
		{
			return new SupBookRecord(false, numberOfSheets);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00008FD2 File Offset: 0x000071D2
		public static SupBookRecord CreateAddInFunctions()
		{
			return new SupBookRecord(true, 0);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00008FDB File Offset: 0x000071DB
		public static SupBookRecord CreateExternalReferences(string url, string[] sheetNames)
		{
			return new SupBookRecord(url, sheetNames);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00008FE4 File Offset: 0x000071E4
		private SupBookRecord(bool IsAddInFuncs, short numberOfSheets)
		{
			this.field_1_number_of_sheets = numberOfSheets;
			this.field_2_encoded_url = null;
			this.field_3_sheet_names = null;
			this._isAddInFunctions = IsAddInFuncs;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00009008 File Offset: 0x00007208
		public SupBookRecord(string url, string[] sheetNames)
		{
			this.field_1_number_of_sheets = (short)sheetNames.Length;
			this.field_2_encoded_url = url;
			this.field_3_sheet_names = sheetNames;
			this._isAddInFunctions = false;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00009030 File Offset: 0x00007230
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

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00009110 File Offset: 0x00007310
		public bool IsExternalReferences
		{
			get
			{
				return this.field_3_sheet_names != null;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000394 RID: 916 RVA: 0x0000911E File Offset: 0x0000731E
		public bool IsInternalReferences
		{
			get
			{
				return this.field_3_sheet_names == null && !this._isAddInFunctions;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00009133 File Offset: 0x00007333
		public bool IsAddInFunctions
		{
			get
			{
				return this.field_3_sheet_names == null && this._isAddInFunctions;
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00009148 File Offset: 0x00007348
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append(" [SUPBOOK ");
			if (this.IsExternalReferences)
			{
				stringBuilder.Append("External References");
				stringBuilder.Append(" nSheets=").Append(this.field_1_number_of_sheets);
				stringBuilder.Append(" url=").Append(this.field_2_encoded_url);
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

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000397 RID: 919 RVA: 0x000091FC File Offset: 0x000073FC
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

		// Token: 0x06000398 RID: 920 RVA: 0x00009248 File Offset: 0x00007448
		public override void Serialize(LittleEndianOutput out1)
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

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000399 RID: 921 RVA: 0x000092B3 File Offset: 0x000074B3
		// (set) Token: 0x0600039A RID: 922 RVA: 0x000092BB File Offset: 0x000074BB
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

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600039B RID: 923 RVA: 0x000092C4 File Offset: 0x000074C4
		public override short Sid
		{
			get
			{
				return 430;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600039C RID: 924 RVA: 0x000092CC File Offset: 0x000074CC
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
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00009314 File Offset: 0x00007514
		private static string DecodeFileName(string encodedUrl)
		{
			return encodedUrl.Substring(1);
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0000931D File Offset: 0x0000751D
		public string[] SheetNames
		{
			get
			{
				return (string[])this.field_3_sheet_names.Clone();
			}
		}

		// Token: 0x040001A8 RID: 424
		public const short sid = 430;

		// Token: 0x040001A9 RID: 425
		private const short SMALL_RECORD_SIZE = 4;

		// Token: 0x040001AA RID: 426
		private const short TAG_INTERNAL_REFERENCES = 1025;

		// Token: 0x040001AB RID: 427
		private const short TAG_ADD_IN_FUNCTIONS = 14849;

		// Token: 0x040001AC RID: 428
		private short field_1_number_of_sheets;

		// Token: 0x040001AD RID: 429
		private string field_2_encoded_url;

		// Token: 0x040001AE RID: 430
		private string[] field_3_sheet_names;

		// Token: 0x040001AF RID: 431
		private bool _isAddInFunctions;
	}
}
