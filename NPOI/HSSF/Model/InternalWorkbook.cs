using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Threading;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Formula.Udf;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000197 RID: 407
	[Serializable]
	public class InternalWorkbook
	{
		// Token: 0x06000CA9 RID: 3241 RVA: 0x00030E64 File Offset: 0x0002F064
		public InternalWorkbook()
		{
			this.records = new WorkbookRecordList();
			this.boundsheets = new List<BoundSheetRecord>();
			this.formats = new List<FormatRecord>();
			this.hyperlinks = new List<HyperlinkRecord>();
			this.numxfs = 0;
			this.numfonts = 0;
			this.maxformatid = -1;
			this.uses1904datewindowing = false;
			this.escherBSERecords = new List<EscherBSERecord>();
			this.commentRecords = new Dictionary<string, NameCommentRecord>();
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00030EE8 File Offset: 0x0002F0E8
		public static InternalWorkbook CreateWorkbook(List<Record> recs)
		{
			InternalWorkbook internalWorkbook = new InternalWorkbook();
			List<Record> list = new List<Record>(recs.Count / 3);
			internalWorkbook.records.Records = list;
			int i = 0;
			while (i < recs.Count)
			{
				Record record = recs[i];
				if (record.Sid == 10)
				{
					list.Add(record);
					IL_332:
					while (i < recs.Count)
					{
						Record record2 = recs[i];
						short sid = record2.Sid;
						if (sid == 440)
						{
							internalWorkbook.hyperlinks.Add((HyperlinkRecord)record2);
						}
						i++;
					}
					if (internalWorkbook.windowOne == null)
					{
						internalWorkbook.windowOne = (WindowOneRecord)InternalWorkbook.CreateWindowOne();
					}
					return internalWorkbook;
				}
				short sid2 = record.Sid;
				if (sid2 <= 92)
				{
					if (sid2 <= 34)
					{
						if (sid2 == 18)
						{
							internalWorkbook.records.Protpos = i;
							goto IL_2E8;
						}
						switch (sid2)
						{
						case 23:
							throw new Exception("Extern sheet is part of LinkTable");
						case 24:
							goto IL_203;
						default:
							if (sid2 != 34)
							{
								goto IL_2E8;
							}
							internalWorkbook.uses1904datewindowing = (((DateWindow1904Record)record).Windowing == 1);
							goto IL_2E8;
						}
					}
					else if (sid2 <= 61)
					{
						if (sid2 == 49)
						{
							internalWorkbook.records.Fontpos = i;
							internalWorkbook.numfonts++;
							goto IL_2E8;
						}
						if (sid2 != 61)
						{
							goto IL_2E8;
						}
						internalWorkbook.windowOne = (WindowOneRecord)record;
						goto IL_2E8;
					}
					else
					{
						if (sid2 == 64)
						{
							internalWorkbook.records.Backuppos = i;
							goto IL_2E8;
						}
						switch (sid2)
						{
						case 91:
							internalWorkbook.fileShare = (FileSharingRecord)record;
							goto IL_2E8;
						case 92:
							internalWorkbook.writeAccess = (WriteAccessRecord)record;
							goto IL_2E8;
						default:
							goto IL_2E8;
						}
					}
				}
				else if (sid2 <= 252)
				{
					if (sid2 <= 146)
					{
						switch (sid2)
						{
						case 133:
							internalWorkbook.boundsheets.Add((BoundSheetRecord)record);
							internalWorkbook.records.Bspos = i;
							goto IL_2E8;
						case 134:
							internalWorkbook.writeProtect = (WriteProtectRecord)record;
							goto IL_2E8;
						default:
							if (sid2 != 146)
							{
								goto IL_2E8;
							}
							internalWorkbook.records.Palettepos = i;
							goto IL_2E8;
						}
					}
					else
					{
						if (sid2 == 224)
						{
							internalWorkbook.records.Xfpos = i;
							internalWorkbook.numxfs++;
							goto IL_2E8;
						}
						if (sid2 != 252)
						{
							goto IL_2E8;
						}
						internalWorkbook.sst = (SSTRecord)record;
						goto IL_2E8;
					}
				}
				else if (sid2 <= 430)
				{
					if (sid2 == 317)
					{
						internalWorkbook.records.Tabpos = i;
						goto IL_2E8;
					}
					if (sid2 != 430)
					{
						goto IL_2E8;
					}
					goto IL_203;
				}
				else
				{
					if (sid2 == 1054)
					{
						internalWorkbook.formats.Add((FormatRecord)record);
						internalWorkbook.maxformatid = ((internalWorkbook.maxformatid >= ((FormatRecord)record).IndexCode) ? internalWorkbook.maxformatid : ((FormatRecord)record).IndexCode);
						goto IL_2E8;
					}
					if (sid2 != 2196)
					{
						goto IL_2E8;
					}
					NameCommentRecord nameCommentRecord = (NameCommentRecord)record;
					internalWorkbook.commentRecords[nameCommentRecord.NameText] = nameCommentRecord;
					goto IL_2E8;
				}
				IL_2EF:
				i++;
				continue;
				IL_203:
				internalWorkbook.linkTable = new LinkTable(recs, i, internalWorkbook.records, internalWorkbook.commentRecords);
				i += internalWorkbook.linkTable.RecordCount - 1;
				goto IL_2EF;
				IL_2E8:
				list.Add(record);
				goto IL_2EF;
			}
			goto IL_332;
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00031249 File Offset: 0x0002F449
		public NameCommentRecord GetNameCommentRecord(NameRecord nameRecord)
		{
			if (this.commentRecords.ContainsKey(nameRecord.NameText))
			{
				return this.commentRecords[nameRecord.NameText];
			}
			return null;
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00031274 File Offset: 0x0002F474
		public static InternalWorkbook CreateWorkbook()
		{
			InternalWorkbook internalWorkbook = new InternalWorkbook();
			List<Record> list = new List<Record>(30);
			internalWorkbook.records.Records = list;
			List<FormatRecord> list2 = new List<FormatRecord>(8);
			list.Add(InternalWorkbook.CreateBOF());
			list.Add(new InterfaceHdrRecord(1200));
			list.Add(InternalWorkbook.CreateMMS());
			list.Add(InterfaceEndRecord.Instance);
			list.Add(InternalWorkbook.CreateWriteAccess());
			list.Add(InternalWorkbook.CreateCodepage());
			list.Add(InternalWorkbook.CreateDSF());
			list.Add(InternalWorkbook.CreateTabId());
			internalWorkbook.records.Tabpos = list.Count - 1;
			list.Add(InternalWorkbook.CreateFnGroupCount());
			list.Add(InternalWorkbook.CreateWindowProtect());
			list.Add(InternalWorkbook.CreateProtect());
			internalWorkbook.records.Protpos = list.Count - 1;
			list.Add(InternalWorkbook.CreatePassword());
			list.Add(InternalWorkbook.CreateProtectionRev4());
			list.Add(InternalWorkbook.CreatePasswordRev4());
			internalWorkbook.windowOne = (WindowOneRecord)InternalWorkbook.CreateWindowOne();
			list.Add(internalWorkbook.windowOne);
			list.Add(InternalWorkbook.CreateBackup());
			internalWorkbook.records.Backuppos = list.Count - 1;
			list.Add(InternalWorkbook.CreateHideObj());
			list.Add(InternalWorkbook.CreateDateWindow1904());
			list.Add(InternalWorkbook.CreatePrecision());
			list.Add(InternalWorkbook.CreateRefreshAll());
			list.Add(InternalWorkbook.CreateBookBool());
			list.Add(InternalWorkbook.CreateFont());
			list.Add(InternalWorkbook.CreateFont());
			list.Add(InternalWorkbook.CreateFont());
			list.Add(InternalWorkbook.CreateFont());
			internalWorkbook.records.Fontpos = list.Count - 1;
			internalWorkbook.numfonts = 4;
			for (int i = 0; i <= 7; i++)
			{
				Record record = InternalWorkbook.CreateFormat(i);
				internalWorkbook.maxformatid = ((internalWorkbook.maxformatid >= ((FormatRecord)record).IndexCode) ? internalWorkbook.maxformatid : ((FormatRecord)record).IndexCode);
				list2.Add((FormatRecord)record);
				list.Add(record);
			}
			internalWorkbook.formats = list2;
			for (int j = 0; j < 21; j++)
			{
				list.Add(InternalWorkbook.CreateExtendedFormat(j));
				internalWorkbook.numxfs++;
			}
			internalWorkbook.records.Xfpos = list.Count - 1;
			for (int k = 0; k < 6; k++)
			{
				list.Add(InternalWorkbook.CreateStyle(k));
			}
			list.Add(InternalWorkbook.CreateUseSelFS());
			int num = 1;
			for (int l = 0; l < num; l++)
			{
				BoundSheetRecord item = (BoundSheetRecord)InternalWorkbook.CreateBoundSheet(l);
				list.Add(item);
				internalWorkbook.boundsheets.Add(item);
				internalWorkbook.records.Bspos = list.Count - 1;
			}
			list.Add(InternalWorkbook.CreateCountry());
			for (int m = 0; m < num; m++)
			{
				internalWorkbook.OrCreateLinkTable.CheckExternSheet(m);
			}
			internalWorkbook.sst = new SSTRecord();
			list.Add(internalWorkbook.sst);
			list.Add(InternalWorkbook.CreateExtendedSST());
			list.Add(EOFRecord.instance);
			return internalWorkbook;
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00031585 File Offset: 0x0002F785
		public NameRecord GetSpecificBuiltinRecord(byte name, int sheetIndex)
		{
			return this.OrCreateLinkTable.GetSpecificBuiltinRecord(name, sheetIndex);
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00031594 File Offset: 0x0002F794
		public ExternalName GetExternalName(int externSheetIndex, int externNameIndex)
		{
			string text = this.linkTable.ResolveNameXText(externSheetIndex, externNameIndex, this);
			if (text == null)
			{
				return null;
			}
			int ix = this.linkTable.ResolveNameXIx(externSheetIndex, externNameIndex);
			return new ExternalName(text, externNameIndex, ix);
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x000315CB File Offset: 0x0002F7CB
		public void RemoveBuiltinRecord(byte name, int sheetIndex)
		{
			this.linkTable.RemoveBuiltinRecord(name, sheetIndex);
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x000315DA File Offset: 0x0002F7DA
		public int NumRecords
		{
			get
			{
				return this.records.Count;
			}
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x000315E8 File Offset: 0x0002F7E8
		public FontRecord GetFontRecordAt(int idx)
		{
			int num = idx;
			if (num > 4)
			{
				num--;
			}
			if (num > this.numfonts - 1)
			{
				throw new IndexOutOfRangeException(string.Concat(new object[]
				{
					"There are only ",
					this.numfonts,
					" font records, you asked for ",
					idx
				}));
			}
			return (FontRecord)this.records[this.records.Fontpos - (this.numfonts - 1) + num];
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0003166C File Offset: 0x0002F86C
		public FontRecord CreateNewFont()
		{
			FontRecord fontRecord = (FontRecord)InternalWorkbook.CreateFont();
			this.records.Add(this.records.Fontpos + 1, fontRecord);
			this.records.Fontpos = this.records.Fontpos + 1;
			this.numfonts++;
			return fontRecord;
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x000316C4 File Offset: 0x0002F8C4
		public void CloneDrawings(InternalSheet sheet)
		{
			this.FindDrawingGroup();
			if (this.drawingManager == null)
			{
				return;
			}
			int num = sheet.AggregateDrawingRecords(this.drawingManager, false);
			if (num != -1)
			{
				EscherAggregate escherAggregate = (EscherAggregate)sheet.FindFirstRecordBySid(9876);
				EscherContainerRecord escherContainer = escherAggregate.GetEscherContainer();
				if (escherContainer == null)
				{
					return;
				}
				EscherDggRecord dgg = this.drawingManager.GetDgg();
				int num2 = (int)this.drawingManager.FindNewDrawingGroupId();
				dgg.AddCluster(num2, 0);
				dgg.DrawingsSaved++;
				EscherDgRecord escherDgRecord = null;
				foreach (object obj in escherContainer.ChildRecords)
				{
					if (obj is EscherDgRecord)
					{
						escherDgRecord = (EscherDgRecord)obj;
						escherDgRecord.Options = (short)(num2 << 4);
					}
					else if (obj is EscherContainerRecord)
					{
						new ArrayList();
						EscherContainerRecord escherContainerRecord = (EscherContainerRecord)obj;
						foreach (object obj2 in escherContainerRecord.ChildRecords)
						{
							EscherContainerRecord escherContainerRecord2 = (EscherContainerRecord)obj2;
							foreach (EscherRecord escherRecord in escherContainerRecord2.ChildRecords)
							{
								int recordId = (int)escherRecord.RecordId;
								if (recordId == -4086)
								{
									EscherSpRecord escherSpRecord = (EscherSpRecord)escherRecord;
									int shapeId = this.drawingManager.AllocateShapeId((short)num2, escherDgRecord);
									escherDgRecord.NumShapes--;
									escherSpRecord.ShapeId = shapeId;
								}
								else if (recordId == -4085)
								{
									EscherOptRecord escherOptRecord = (EscherOptRecord)escherRecord;
									EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)escherOptRecord.Lookup(260);
									if (escherSimpleProperty != null)
									{
										int propertyValue = escherSimpleProperty.PropertyValue;
										EscherBSERecord bserecord = this.GetBSERecord(propertyValue);
										bserecord.Ref++;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x000318C0 File Offset: 0x0002FAC0
		public int NumberOfFontRecords
		{
			get
			{
				return this.numfonts;
			}
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x000318C8 File Offset: 0x0002FAC8
		public void SetSheetBof(int sheetIndex, int pos)
		{
			this.CheckSheets(sheetIndex);
			this.GetBoundSheetRec(sheetIndex).PositionOfBof = pos;
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x000318DE File Offset: 0x0002FADE
		public BackupRecord BackupRecord
		{
			get
			{
				return (BackupRecord)this.records[this.records.Backuppos];
			}
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x000318FC File Offset: 0x0002FAFC
		public void SetSheetName(int sheetnum, string sheetname)
		{
			this.CheckSheets(sheetnum);
			if (sheetname.Length > 31)
			{
				sheetname = sheetname.Substring(0, 31);
			}
			BoundSheetRecord boundSheetRecord = this.boundsheets[sheetnum];
			boundSheetRecord.Sheetname = sheetname;
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00031939 File Offset: 0x0002FB39
		private BoundSheetRecord GetBoundSheetRec(int sheetIndex)
		{
			return this.boundsheets[sheetIndex];
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x00031948 File Offset: 0x0002FB48
		public bool ContainsSheetName(string name, int excludeSheetIdx)
		{
			string text = name;
			if (text.Length > 31)
			{
				text = text.Substring(0, 31);
			}
			for (int i = 0; i < this.boundsheets.Count; i++)
			{
				BoundSheetRecord boundSheetRec = this.GetBoundSheetRec(i);
				if (excludeSheetIdx != i)
				{
					string text2 = boundSheetRec.Sheetname;
					if (text2.Length > 31)
					{
						text2 = text2.Substring(0, 31);
					}
					if (text.Equals(text2, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x000319B8 File Offset: 0x0002FBB8
		public void SetSheetName(int sheetnum, string sheetname, short encoding)
		{
			this.CheckSheets(sheetnum);
			BoundSheetRecord boundSheetRecord = this.boundsheets[sheetnum];
			boundSheetRecord.Sheetname = sheetname;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x000319E0 File Offset: 0x0002FBE0
		public void SetSheetOrder(string sheetname, int pos)
		{
			int sheetIndex = this.GetSheetIndex(sheetname);
			BoundSheetRecord item = this.boundsheets[sheetIndex];
			this.boundsheets.RemoveAt(sheetIndex);
			this.boundsheets.Insert(pos, item);
			int num = this.records.Bspos - (this.boundsheets.Count - 1);
			Record r = this.records[num + sheetIndex];
			this.records.Remove(num + sheetIndex);
			this.records.Add(num + pos, r);
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x00031A61 File Offset: 0x0002FC61
		public string GetSheetName(int sheetIndex)
		{
			return this.GetBoundSheetRec(sheetIndex).Sheetname;
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00031A6F File Offset: 0x0002FC6F
		public bool IsSheetHidden(int sheetnum)
		{
			return this.GetBoundSheetRec(sheetnum).IsHidden;
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x00031A7D File Offset: 0x0002FC7D
		public bool IsSheetVeryHidden(int sheetnum)
		{
			return this.GetBoundSheetRec(sheetnum).IsVeryHidden;
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00031A8C File Offset: 0x0002FC8C
		public void SetSheetHidden(int sheetnum, bool hidden)
		{
			BoundSheetRecord boundSheetRecord = this.boundsheets[sheetnum];
			boundSheetRecord.IsHidden = hidden;
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00031AB0 File Offset: 0x0002FCB0
		public void SetSheetHidden(int sheetnum, int hidden)
		{
			BoundSheetRecord boundSheetRec = this.GetBoundSheetRec(sheetnum);
			bool isHidden = false;
			bool isVeryHidden = false;
			if (hidden != 0)
			{
				if (hidden == 1)
				{
					isHidden = true;
				}
				else
				{
					if (hidden != 2)
					{
						throw new ArgumentException("Invalid hidden flag " + hidden + " given, must be 0, 1 or 2");
					}
					isVeryHidden = true;
				}
			}
			boundSheetRec.IsHidden = isHidden;
			boundSheetRec.IsVeryHidden = isVeryHidden;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00031B08 File Offset: 0x0002FD08
		public int GetSheetIndex(string name)
		{
			int result = -1;
			for (int i = 0; i < this.boundsheets.Count; i++)
			{
				string sheetName = this.GetSheetName(i);
				if (sheetName.Equals(name, StringComparison.OrdinalIgnoreCase))
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00031B44 File Offset: 0x0002FD44
		private void CheckSheets(int sheetnum)
		{
			if (this.boundsheets.Count <= sheetnum)
			{
				if (this.boundsheets.Count + 1 <= sheetnum)
				{
					throw new Exception("Sheet number out of bounds!");
				}
				BoundSheetRecord boundSheetRecord = (BoundSheetRecord)InternalWorkbook.CreateBoundSheet(sheetnum);
				this.records.Add(this.records.Bspos + 1, boundSheetRecord);
				this.records.Bspos = this.records.Bspos + 1;
				this.boundsheets.Add(boundSheetRecord);
				this.OrCreateLinkTable.CheckExternSheet(sheetnum);
				this.FixTabIdRecord();
			}
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00031BD8 File Offset: 0x0002FDD8
		public void RemoveSheet(int sheetIndex)
		{
			if (this.boundsheets.Count > sheetIndex)
			{
				this.records.Remove(this.records.Bspos - (this.boundsheets.Count - 1) + sheetIndex);
				this.boundsheets.RemoveAt(sheetIndex);
				this.FixTabIdRecord();
			}
			int num = sheetIndex + 1;
			for (int i = 0; i < this.NumNames; i++)
			{
				NameRecord nameRecord = this.GetNameRecord(i);
				if (nameRecord.SheetNumber == num)
				{
					nameRecord.SheetNumber = 0;
				}
				else if (nameRecord.SheetNumber > num)
				{
					nameRecord.SheetNumber--;
				}
			}
			if (this.linkTable != null)
			{
				for (int j = sheetIndex + 1; j < this.NumSheets + 1; j++)
				{
					this.linkTable.RemoveSheet(j);
				}
			}
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00031C9C File Offset: 0x0002FE9C
		private int FixTabIdRecord()
		{
			TabIdRecord tabIdRecord = (TabIdRecord)this.records[this.records.Tabpos];
			int recordSize = tabIdRecord.RecordSize;
			short[] array = new short[this.boundsheets.Count];
			short num = 0;
			while ((int)num < array.Length)
			{
				array[(int)num] = num;
				num += 1;
			}
			tabIdRecord.SetTabIdArray(array);
			return tabIdRecord.RecordSize - recordSize;
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x00031CFF File Offset: 0x0002FEFF
		public int NumSheets
		{
			get
			{
				return this.boundsheets.Count;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x00031D0C File Offset: 0x0002FF0C
		public int NumExFormats
		{
			get
			{
				return this.numxfs;
			}
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00031D14 File Offset: 0x0002FF14
		public int GetFontIndex(FontRecord font)
		{
			int i = 0;
			while (i <= this.numfonts)
			{
				FontRecord fontRecord = (FontRecord)this.records[this.records.Fontpos - (this.numfonts - 1) + i];
				if (fontRecord == font)
				{
					if (i > 3)
					{
						return i + 1;
					}
					return i;
				}
				else
				{
					i++;
				}
			}
			throw new ArgumentException("Could not find that font!");
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00031D74 File Offset: 0x0002FF74
		public StyleRecord GetStyleRecord(int xfIndex)
		{
			bool flag = false;
			int num = this.records.Xfpos;
			while (num < this.records.Count && !flag)
			{
				Record record = this.records[num];
				if (!(record is ExtendedFormatRecord))
				{
					if (record is StyleRecord)
					{
						StyleRecord styleRecord = (StyleRecord)record;
						if ((int)styleRecord.XFIndex == xfIndex)
						{
							return styleRecord;
						}
					}
					else
					{
						flag = true;
					}
				}
				num++;
			}
			return null;
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00031DD8 File Offset: 0x0002FFD8
		public ExtendedFormatRecord GetExFormatAt(int index)
		{
			int num = this.records.Xfpos - (this.numxfs - 1);
			num += index;
			return (ExtendedFormatRecord)this.records[num];
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00031E14 File Offset: 0x00030014
		public ExtendedFormatRecord CreateCellXF()
		{
			ExtendedFormatRecord extendedFormatRecord = InternalWorkbook.CreateExtendedFormat();
			this.records.Add(this.records.Xfpos + 1, extendedFormatRecord);
			this.records.Xfpos = this.records.Xfpos + 1;
			this.numxfs++;
			return extendedFormatRecord;
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00031E67 File Offset: 0x00030067
		public int AddSSTString(UnicodeString str)
		{
			if (this.sst == null)
			{
				this.InsertSST();
			}
			return this.sst.AddString(str);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00031E84 File Offset: 0x00030084
		public UnicodeString GetSSTString(int str)
		{
			if (this.sst == null)
			{
				this.InsertSST();
			}
			return this.sst.GetString(str);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x00031EB0 File Offset: 0x000300B0
		public void InsertSST()
		{
			this.sst = new SSTRecord();
			this.records.Add(this.records.Count - 1, InternalWorkbook.CreateExtendedSST());
			this.records.Add(this.records.Count - 2, this.sst);
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00031F04 File Offset: 0x00030104
		public int Serialize(int offset, byte[] data)
		{
			int num = 0;
			SSTRecord sstrecord = null;
			int num2 = 0;
			bool flag = false;
			for (int i = 0; i < this.records.Count; i++)
			{
				Record record = this.records[i];
				if (record.Sid != 449 || ((RecalcIdRecord)record).IsNeeded)
				{
					int num3 = 0;
					if (record is SSTRecord)
					{
						sstrecord = (SSTRecord)record;
						num2 = num;
					}
					if (record.Sid == 255 && sstrecord != null)
					{
						record = sstrecord.CreateExtSSTRecord(num2 + offset);
					}
					if (record is BoundSheetRecord)
					{
						if (!flag)
						{
							for (int j = 0; j < this.boundsheets.Count; j++)
							{
								num3 += this.boundsheets[j].Serialize(num + offset + num3, data);
							}
							flag = true;
						}
					}
					else
					{
						num3 = record.Serialize(num + offset, data);
					}
					num += num3;
				}
			}
			return num;
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x00031FF4 File Offset: 0x000301F4
		public void PreSerialize()
		{
			if (this.records.Tabpos > 0)
			{
				TabIdRecord tabIdRecord = (TabIdRecord)this.records[this.records.Tabpos];
				if (tabIdRecord._tabids.Length < this.boundsheets.Count)
				{
					this.FixTabIdRecord();
				}
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x00032048 File Offset: 0x00030248
		public int Size
		{
			get
			{
				int num = 0;
				SSTRecord sstrecord = null;
				for (int i = 0; i < this.records.Count; i++)
				{
					Record record = this.records[i];
					if (record.Sid != 449 || ((RecalcIdRecord)record).IsNeeded)
					{
						if (record is SSTRecord)
						{
							sstrecord = (SSTRecord)record;
						}
						if (record.Sid == 255 && sstrecord != null)
						{
							num += sstrecord.CalcExtSSTRecordSize();
						}
						else
						{
							num += record.RecordSize;
						}
					}
				}
				return num;
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x000320CC File Offset: 0x000302CC
		private static Record CreateBOF()
		{
			return new BOFRecord
			{
				Version = 1536,
				Type = BOFRecordType.Workbook,
				Build = 4307,
				BuildYear = 1996,
				HistoryBitMask = 65,
				RequiredVersion = 6
			};
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00032117 File Offset: 0x00030317
		[Obsolete]
		protected Record CreateInterfaceHdr()
		{
			return null;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0003211C File Offset: 0x0003031C
		private static Record CreateMMS()
		{
			return new MMSRecord
			{
				AddMenuCount = 0,
				DelMenuCount = 0
			};
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0003213E File Offset: 0x0003033E
		[Obsolete]
		protected Record CreateInterfaceEnd()
		{
			return null;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00032144 File Offset: 0x00030344
		private static Record CreateWriteAccess()
		{
			WriteAccessRecord writeAccessRecord = new WriteAccessRecord();
			string text = "NPOI";
			try
			{
				string text2 = Environment.UserName;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = text;
				}
				writeAccessRecord.Username = text2;
			}
			catch (SecurityException)
			{
				writeAccessRecord.Username = text;
			}
			return writeAccessRecord;
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00032194 File Offset: 0x00030394
		private static Record CreateCodepage()
		{
			return new CodepageRecord
			{
				Codepage = 1200
			};
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x000321B3 File Offset: 0x000303B3
		private static Record CreateDSF()
		{
			return new DSFRecord(false);
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x000321BC File Offset: 0x000303BC
		private static Record CreateTabId()
		{
			TabIdRecord tabIdRecord = new TabIdRecord();
			short[] array = new short[1];
			short[] tabIdArray = array;
			tabIdRecord.SetTabIdArray(tabIdArray);
			return tabIdRecord;
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x000321E0 File Offset: 0x000303E0
		private static Record CreateFnGroupCount()
		{
			return new FnGroupCountRecord
			{
				Count = 14
			};
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x000321FC File Offset: 0x000303FC
		private static Record CreateWindowProtect()
		{
			return new WindowProtectRecord(false);
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00032204 File Offset: 0x00030404
		private static ProtectRecord CreateProtect()
		{
			return new ProtectRecord(false);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0003220C File Offset: 0x0003040C
		private static Record CreatePassword()
		{
			return new PasswordRecord(0);
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00032214 File Offset: 0x00030414
		private static ProtectionRev4Record CreateProtectionRev4()
		{
			return new ProtectionRev4Record(false);
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0003221C File Offset: 0x0003041C
		private static Record CreatePasswordRev4()
		{
			return new PasswordRev4Record(0);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00032224 File Offset: 0x00030424
		private static Record CreateWindowOne()
		{
			return new WindowOneRecord
			{
				HorizontalHold = 360,
				VerticalHold = 270,
				Width = 14940,
				Height = 9150,
				Options = 56,
				ActiveSheetIndex = 0,
				FirstVisibleTab = 0,
				NumSelectedTabs = 1,
				TabWidthRatio = 600
			};
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0003228C File Offset: 0x0003048C
		private static Record CreateBackup()
		{
			return new BackupRecord
			{
				Backup = 0
			};
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x000322A8 File Offset: 0x000304A8
		private static Record CreateHideObj()
		{
			HideObjRecord hideObjRecord = new HideObjRecord();
			hideObjRecord.SetHideObj(0);
			return hideObjRecord;
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x000322C4 File Offset: 0x000304C4
		private static Record CreateDateWindow1904()
		{
			return new DateWindow1904Record
			{
				Windowing = 0
			};
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x000322E0 File Offset: 0x000304E0
		private static Record CreatePrecision()
		{
			return new PrecisionRecord
			{
				FullPrecision = true
			};
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x000322FB File Offset: 0x000304FB
		private static Record CreateRefreshAll()
		{
			return new RefreshAllRecord(false);
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00032304 File Offset: 0x00030504
		private static Record CreateBookBool()
		{
			return new BookBoolRecord
			{
				SaveLinkValues = 0
			};
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x00032320 File Offset: 0x00030520
		private static Record CreateFont()
		{
			return new FontRecord
			{
				FontHeight = 200,
				Attributes = 0,
				ColorPaletteIndex = short.MaxValue,
				BoldWeight = 400,
				FontName = "Arial"
			};
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00032368 File Offset: 0x00030568
		private static Record CreateExtendedFormat(int id)
		{
			ExtendedFormatRecord extendedFormatRecord = new ExtendedFormatRecord();
			switch (id)
			{
			case 0:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = 0;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 1:
				extendedFormatRecord.FontIndex = 1;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 2:
				extendedFormatRecord.FontIndex = 1;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 3:
				extendedFormatRecord.FontIndex = 2;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 4:
				extendedFormatRecord.FontIndex = 2;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 5:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 6:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 7:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 8:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 9:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 10:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 11:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 12:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 13:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 14:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -3072;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 15:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = 1;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = 0;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 16:
				extendedFormatRecord.FontIndex = 1;
				extendedFormatRecord.FormatIndex = 43;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -2048;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 17:
				extendedFormatRecord.FontIndex = 1;
				extendedFormatRecord.FormatIndex = 41;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -2048;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 18:
				extendedFormatRecord.FontIndex = 1;
				extendedFormatRecord.FormatIndex = 44;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -2048;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 19:
				extendedFormatRecord.FontIndex = 1;
				extendedFormatRecord.FormatIndex = 42;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -2048;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 20:
				extendedFormatRecord.FontIndex = 1;
				extendedFormatRecord.FormatIndex = 9;
				extendedFormatRecord.CellOptions = -11;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = -2048;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 21:
				extendedFormatRecord.FontIndex = 5;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = 1;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = 2048;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 22:
				extendedFormatRecord.FontIndex = 6;
				extendedFormatRecord.FormatIndex = 0;
				extendedFormatRecord.CellOptions = 1;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = 23552;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 23:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 49;
				extendedFormatRecord.CellOptions = 1;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = 23552;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 24:
				extendedFormatRecord.FontIndex = 0;
				extendedFormatRecord.FormatIndex = 8;
				extendedFormatRecord.CellOptions = 1;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = 23552;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			case 25:
				extendedFormatRecord.FontIndex = 6;
				extendedFormatRecord.FormatIndex = 8;
				extendedFormatRecord.CellOptions = 1;
				extendedFormatRecord.AlignmentOptions = 32;
				extendedFormatRecord.IndentionOptions = 23552;
				extendedFormatRecord.BorderOptions = 0;
				extendedFormatRecord.PaletteOptions = 0;
				extendedFormatRecord.AdtlPaletteOptions = 0;
				extendedFormatRecord.FillPaletteOptions = 8384;
				break;
			}
			return extendedFormatRecord;
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00032BD0 File Offset: 0x00030DD0
		private static ExtendedFormatRecord CreateExtendedFormat()
		{
			return new ExtendedFormatRecord
			{
				FontIndex = 0,
				FormatIndex = 0,
				CellOptions = 1,
				AlignmentOptions = 32,
				IndentionOptions = 0,
				BorderOptions = 0,
				PaletteOptions = 0,
				AdtlPaletteOptions = 0,
				FillPaletteOptions = 8384,
				TopBorderPaletteIdx = 8,
				BottomBorderPaletteIdx = 8,
				LeftBorderPaletteIdx = 8,
				RightBorderPaletteIdx = 8
			};
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00032C44 File Offset: 0x00030E44
		public StyleRecord CreateStyleRecord(int xfIndex)
		{
			StyleRecord styleRecord = new StyleRecord();
			styleRecord.XFIndex = (short)xfIndex;
			int num = -1;
			int num2 = this.records.Xfpos;
			while (num2 < this.records.Count && num == -1)
			{
				Record record = this.records[num2];
				if (!(record is ExtendedFormatRecord) && !(record is StyleRecord))
				{
					num = num2;
				}
				num2++;
			}
			if (num == -1)
			{
				throw new InvalidOperationException("No XF Records found!");
			}
			this.records.Add(num, styleRecord);
			return styleRecord;
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00032CC4 File Offset: 0x00030EC4
		private static Record CreateStyle(int id)
		{
			StyleRecord styleRecord = new StyleRecord();
			switch (id)
			{
			case 0:
				styleRecord.XFIndex = -32752;
				styleRecord.SetBuiltinStyle(3);
				styleRecord.OutlineStyleLevel = 255;
				break;
			case 1:
				styleRecord.XFIndex = -32751;
				styleRecord.SetBuiltinStyle(6);
				styleRecord.OutlineStyleLevel = 255;
				break;
			case 2:
				styleRecord.XFIndex = -32750;
				styleRecord.SetBuiltinStyle(4);
				styleRecord.OutlineStyleLevel = 255;
				break;
			case 3:
				styleRecord.XFIndex = -32749;
				styleRecord.SetBuiltinStyle(7);
				styleRecord.OutlineStyleLevel = 255;
				break;
			case 4:
				styleRecord.XFIndex = short.MinValue;
				styleRecord.SetBuiltinStyle(0);
				styleRecord.OutlineStyleLevel = 255;
				break;
			case 5:
				styleRecord.XFIndex = -32748;
				styleRecord.SetBuiltinStyle(5);
				styleRecord.OutlineStyleLevel = 255;
				break;
			}
			return styleRecord;
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00032DB8 File Offset: 0x00030FB8
		private static PaletteRecord CreatePalette()
		{
			return new PaletteRecord();
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00032DBF File Offset: 0x00030FBF
		private static UseSelFSRecord CreateUseSelFS()
		{
			return new UseSelFSRecord(false);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00032DC7 File Offset: 0x00030FC7
		private static Record CreateBoundSheet(int id)
		{
			return new BoundSheetRecord("Sheet" + (id + 1));
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00032DE0 File Offset: 0x00030FE0
		private static Record CreateCountry()
		{
			CountryRecord countryRecord = new CountryRecord();
			countryRecord.DefaultCountry = 1;
			if (Thread.CurrentThread.CurrentCulture.Name.Equals("ru_RU"))
			{
				countryRecord.CurrentCountry = 7;
			}
			else
			{
				countryRecord.CurrentCountry = 1;
			}
			return countryRecord;
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00032E28 File Offset: 0x00031028
		private static Record CreateExtendedSST()
		{
			return new ExtSSTRecord
			{
				NumStringsPerBucket = 8
			};
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00032E43 File Offset: 0x00031043
		private LinkTable OrCreateLinkTable
		{
			get
			{
				return this.GetOrCreateLinkTable();
			}
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00032E4B File Offset: 0x0003104B
		private LinkTable GetOrCreateLinkTable()
		{
			if (this.linkTable == null)
			{
				this.linkTable = new LinkTable((int)((short)this.NumSheets), this.records);
			}
			return this.linkTable;
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00032E73 File Offset: 0x00031073
		public int LinkExternalWorkbook(string name, IWorkbook externalWorkbook)
		{
			return this.GetOrCreateLinkTable().LinkExternalWorkbook(name, externalWorkbook);
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00032E84 File Offset: 0x00031084
		public string FindSheetFirstNameFromExternSheet(int externSheetIndex)
		{
			int firstInternalSheetIndexForExtIndex = this.linkTable.GetFirstInternalSheetIndexForExtIndex(externSheetIndex);
			return this.FindSheetNameFromIndex(firstInternalSheetIndexForExtIndex);
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00032EA8 File Offset: 0x000310A8
		public string FindSheetLastNameFromExternSheet(int externSheetIndex)
		{
			int lastInternalSheetIndexForExtIndex = this.linkTable.GetLastInternalSheetIndexForExtIndex(externSheetIndex);
			return this.FindSheetNameFromIndex(lastInternalSheetIndexForExtIndex);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00032EC9 File Offset: 0x000310C9
		private string FindSheetNameFromIndex(int internalSheetIndex)
		{
			if (internalSheetIndex < 0)
			{
				return "";
			}
			if (internalSheetIndex >= this.boundsheets.Count)
			{
				return "";
			}
			return this.GetSheetName(internalSheetIndex);
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00032EF0 File Offset: 0x000310F0
		public ExternalSheet GetExternalSheet(int externSheetIndex)
		{
			string[] externalBookAndSheetName = this.linkTable.GetExternalBookAndSheetName(externSheetIndex);
			if (externalBookAndSheetName == null)
			{
				return null;
			}
			if (externalBookAndSheetName.Length == 2)
			{
				return new ExternalSheet(externalBookAndSheetName[0], externalBookAndSheetName[1]);
			}
			return new ExternalSheetRange(externalBookAndSheetName[0], externalBookAndSheetName[1], externalBookAndSheetName[2]);
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00032F2F File Offset: 0x0003112F
		public int GetFirstSheetIndexFromExternSheetIndex(int externSheetNumber)
		{
			return this.linkTable.GetFirstInternalSheetIndexForExtIndex(externSheetNumber);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00032F3D File Offset: 0x0003113D
		public int GetLastSheetIndexFromExternSheetIndex(int externSheetNumber)
		{
			return this.linkTable.GetLastInternalSheetIndexForExtIndex(externSheetNumber);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00032F4B File Offset: 0x0003114B
		public int CheckExternSheet(int sheetNumber)
		{
			return this.OrCreateLinkTable.CheckExternSheet(sheetNumber);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00032F59 File Offset: 0x00031159
		public short checkExternSheet(int firstSheetNumber, int lastSheetNumber)
		{
			return (short)this.OrCreateLinkTable.CheckExternSheet(firstSheetNumber, lastSheetNumber);
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00032F69 File Offset: 0x00031169
		public int GetExternalSheetIndex(string workbookName, string sheetName)
		{
			return this.OrCreateLinkTable.GetExternalSheetIndex(workbookName, sheetName, sheetName);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00032F79 File Offset: 0x00031179
		public int GetExternalSheetIndex(string workbookName, string firstSheetName, string lastSheetName)
		{
			return this.OrCreateLinkTable.GetExternalSheetIndex(workbookName, firstSheetName, lastSheetName);
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x00032F89 File Offset: 0x00031189
		public int NumNames
		{
			get
			{
				if (this.linkTable == null)
				{
					return 0;
				}
				return this.linkTable.NumNames;
			}
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00032FA0 File Offset: 0x000311A0
		public NameXPtg GetNameXPtg(string name, int sheetRefIndex, UDFFinder udf)
		{
			LinkTable orCreateLinkTable = this.OrCreateLinkTable;
			NameXPtg nameXPtg = orCreateLinkTable.GetNameXPtg(name, sheetRefIndex);
			if (nameXPtg == null && udf.FindFunction(name) != null)
			{
				nameXPtg = orCreateLinkTable.AddNameXPtg(name);
			}
			return nameXPtg;
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00032FD2 File Offset: 0x000311D2
		public NameXPtg GetNameXPtg(string name, UDFFinder udf)
		{
			return this.GetNameXPtg(name, -1, udf);
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x00032FDD File Offset: 0x000311DD
		public NameRecord GetNameRecord(int index)
		{
			return this.linkTable.GetNameRecord(index);
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00032FEB File Offset: 0x000311EB
		public NameRecord CreateName()
		{
			return this.AddName(new NameRecord());
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00032FF8 File Offset: 0x000311F8
		public NameRecord AddName(NameRecord name)
		{
			this.OrCreateLinkTable.AddName(name);
			return name;
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00033008 File Offset: 0x00031208
		public NameRecord CreateBuiltInName(byte builtInName, int index)
		{
			if (index == -1 || index + 1 > 32767)
			{
				throw new ArgumentException("Index is not valid [" + index + "]");
			}
			NameRecord nameRecord = new NameRecord(builtInName, (int)((short)index));
			this.AddName(nameRecord);
			return nameRecord;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00033050 File Offset: 0x00031250
		public void RemoveName(int namenum)
		{
			if (this.linkTable.NumNames > namenum)
			{
				int num = this.FindFirstRecordLocBySid(24);
				this.records.Remove(num + namenum);
				this.linkTable.RemoveName(namenum);
			}
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00033090 File Offset: 0x00031290
		public void UpdateNameCommentRecordCache(NameCommentRecord commentRecord)
		{
			if (this.commentRecords.ContainsValue(commentRecord))
			{
				foreach (KeyValuePair<string, NameCommentRecord> keyValuePair in this.commentRecords)
				{
					if (keyValuePair.Value.Equals(commentRecord))
					{
						this.commentRecords.Remove(keyValuePair.Key);
						break;
					}
				}
			}
			this.commentRecords[commentRecord.NameText] = commentRecord;
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00033120 File Offset: 0x00031320
		public short GetFormat(string format, bool CreateIfNotFound)
		{
			foreach (object obj in this.formats)
			{
				FormatRecord formatRecord = (FormatRecord)obj;
				if (formatRecord.FormatString.Equals(format))
				{
					return (short)formatRecord.IndexCode;
				}
			}
			if (CreateIfNotFound)
			{
				return (short)this.CreateFormat(format);
			}
			return -1;
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x00033177 File Offset: 0x00031377
		public List<FormatRecord> Formats
		{
			get
			{
				return this.formats;
			}
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x00033180 File Offset: 0x00031380
		public int CreateFormat(string formatString)
		{
			this.maxformatid = (int)((this.maxformatid >= 164) ? ((short)(this.maxformatid + 1)) : 164);
			FormatRecord formatRecord = new FormatRecord(this.maxformatid, formatString);
			int num = 0;
			while (num < this.records.Count && this.records[num].Sid != 1054)
			{
				num++;
			}
			num += this.formats.Count;
			this.formats.Add(formatRecord);
			this.records.Add(num, formatRecord);
			return this.maxformatid;
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00033218 File Offset: 0x00031418
		private static FormatRecord CreateFormat(int id)
		{
			switch (id)
			{
			case 0:
				return new FormatRecord(5, BuiltinFormats.GetBuiltinFormat(5));
			case 1:
				return new FormatRecord(6, BuiltinFormats.GetBuiltinFormat(6));
			case 2:
				return new FormatRecord(7, BuiltinFormats.GetBuiltinFormat(7));
			case 3:
				return new FormatRecord(8, BuiltinFormats.GetBuiltinFormat(8));
			case 4:
				return new FormatRecord(42, BuiltinFormats.GetBuiltinFormat(42));
			case 5:
				return new FormatRecord(41, BuiltinFormats.GetBuiltinFormat(41));
			case 6:
				return new FormatRecord(44, BuiltinFormats.GetBuiltinFormat(44));
			case 7:
				return new FormatRecord(43, BuiltinFormats.GetBuiltinFormat(43));
			default:
				throw new ArgumentException("Unexpected id " + id);
			}
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x000332D4 File Offset: 0x000314D4
		public Record FindFirstRecordBySid(short sid)
		{
			foreach (object obj in this.records)
			{
				Record record = (Record)obj;
				if (record.Sid == sid)
				{
					return record;
				}
			}
			return null;
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00033310 File Offset: 0x00031510
		public int FindFirstRecordLocBySid(short sid)
		{
			int num = 0;
			foreach (object obj in this.records)
			{
				Record record = (Record)obj;
				if (record.Sid == sid)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00033354 File Offset: 0x00031554
		public Record FindNextRecordBySid(short sid, int pos)
		{
			int num = 0;
			foreach (object obj in this.records)
			{
				Record record = (Record)obj;
				if (record.Sid == sid && num++ == pos)
				{
					return record;
				}
			}
			return null;
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x00033399 File Offset: 0x00031599
		public IList Hyperlinks
		{
			get
			{
				return this.hyperlinks;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x000333A1 File Offset: 0x000315A1
		public IList Records
		{
			get
			{
				return this.records.Records;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x000333AE File Offset: 0x000315AE
		public bool IsUsing1904DateWindowing
		{
			get
			{
				return this.uses1904datewindowing;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x000333B8 File Offset: 0x000315B8
		public PaletteRecord CustomPalette
		{
			get
			{
				int palettepos = this.records.Palettepos;
				PaletteRecord paletteRecord;
				if (palettepos != -1)
				{
					Record record = this.records[palettepos];
					if (!(record is PaletteRecord))
					{
						throw new Exception("InternalError: Expected PaletteRecord but got a '" + record + "'");
					}
					paletteRecord = (PaletteRecord)record;
				}
				else
				{
					paletteRecord = InternalWorkbook.CreatePalette();
					this.records.Add(1, paletteRecord);
					this.records.Palettepos = 1;
				}
				return paletteRecord;
			}
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0003342C File Offset: 0x0003162C
		public DrawingManager2 FindDrawingGroup()
		{
			if (this.drawingManager != null)
			{
				return this.drawingManager;
			}
			foreach (object obj in this.records)
			{
				Record record = (Record)obj;
				if (record is DrawingGroupRecord)
				{
					DrawingGroupRecord drawingGroupRecord = (DrawingGroupRecord)record;
					drawingGroupRecord.ProcessChildRecords();
					EscherContainerRecord escherContainer = drawingGroupRecord.GetEscherContainer();
					if (escherContainer != null)
					{
						EscherDggRecord escherDggRecord = null;
						EscherContainerRecord escherContainerRecord = null;
						foreach (object obj2 in escherContainer.ChildRecords)
						{
							EscherRecord escherRecord = (EscherRecord)obj2;
							if (escherRecord is EscherDggRecord)
							{
								escherDggRecord = (EscherDggRecord)escherRecord;
							}
							else if (escherRecord.RecordId == -4095)
							{
								escherContainerRecord = (EscherContainerRecord)escherRecord;
							}
						}
						if (escherDggRecord != null)
						{
							this.drawingManager = new DrawingManager2(escherDggRecord);
							if (escherContainerRecord != null)
							{
								foreach (EscherRecord escherRecord2 in escherContainerRecord.ChildRecords)
								{
									if (escherRecord2 is EscherBSERecord)
									{
										this.escherBSERecords.Add((EscherBSERecord)escherRecord2);
									}
								}
							}
							return this.drawingManager;
						}
					}
				}
			}
			int num = this.FindFirstRecordLocBySid(235);
			if (num != -1)
			{
				DrawingGroupRecord drawingGroupRecord2 = (DrawingGroupRecord)this.records[num];
				EscherDggRecord escherDggRecord2 = null;
				EscherContainerRecord escherContainerRecord2 = null;
				foreach (object obj3 in drawingGroupRecord2.EscherRecords)
				{
					EscherRecord escherRecord3 = (EscherRecord)obj3;
					if (escherRecord3 is EscherDggRecord)
					{
						escherDggRecord2 = (EscherDggRecord)escherRecord3;
					}
					else if (escherRecord3.RecordId == -4095)
					{
						escherContainerRecord2 = (EscherContainerRecord)escherRecord3;
					}
				}
				if (escherDggRecord2 != null)
				{
					this.drawingManager = new DrawingManager2(escherDggRecord2);
					if (escherContainerRecord2 != null)
					{
						foreach (EscherRecord escherRecord4 in escherContainerRecord2.ChildRecords)
						{
							if (escherRecord4 is EscherBSERecord)
							{
								this.escherBSERecords.Add((EscherBSERecord)escherRecord4);
							}
						}
					}
				}
			}
			return this.drawingManager;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00033668 File Offset: 0x00031868
		public void CreateDrawingGroup()
		{
			if (this.drawingManager == null)
			{
				EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
				EscherDggRecord escherDggRecord = new EscherDggRecord();
				EscherOptRecord escherOptRecord = new EscherOptRecord();
				EscherSplitMenuColorsRecord escherSplitMenuColorsRecord = new EscherSplitMenuColorsRecord();
				escherContainerRecord.RecordId = -4096;
				escherContainerRecord.Options = 15;
				escherDggRecord.RecordId = -4090;
				escherDggRecord.Options = 0;
				escherDggRecord.ShapeIdMax = 1024;
				escherDggRecord.NumShapesSaved = 0;
				escherDggRecord.DrawingsSaved = 0;
				escherDggRecord.FileIdClusters = new EscherDggRecord.FileIdCluster[0];
				this.drawingManager = new DrawingManager2(escherDggRecord);
				EscherContainerRecord escherContainerRecord2 = null;
				if (this.escherBSERecords.Count > 0)
				{
					escherContainerRecord2 = new EscherContainerRecord();
					escherContainerRecord2.RecordId = -4095;
					escherContainerRecord2.Options = (short)(this.escherBSERecords.Count << 4 | 15);
					foreach (object obj in this.escherBSERecords)
					{
						EscherRecord record = (EscherRecord)obj;
						escherContainerRecord2.AddChildRecord(record);
					}
				}
				escherOptRecord.RecordId = -4085;
				escherOptRecord.Options = 51;
				escherOptRecord.AddEscherProperty(new EscherBoolProperty(191, 524296));
				escherOptRecord.AddEscherProperty(new EscherRGBProperty(385, 134217793));
				escherOptRecord.AddEscherProperty(new EscherRGBProperty(448, 134217792));
				escherSplitMenuColorsRecord.RecordId = -3810;
				escherSplitMenuColorsRecord.Options = 64;
				escherSplitMenuColorsRecord.Color1 = 134217741;
				escherSplitMenuColorsRecord.Color2 = 134217740;
				escherSplitMenuColorsRecord.Color3 = 134217751;
				escherSplitMenuColorsRecord.Color4 = 268435703;
				escherContainerRecord.AddChildRecord(escherDggRecord);
				if (escherContainerRecord2 != null)
				{
					escherContainerRecord.AddChildRecord(escherContainerRecord2);
				}
				escherContainerRecord.AddChildRecord(escherOptRecord);
				escherContainerRecord.AddChildRecord(escherSplitMenuColorsRecord);
				int num = this.FindFirstRecordLocBySid(235);
				if (num == -1)
				{
					DrawingGroupRecord drawingGroupRecord = new DrawingGroupRecord();
					drawingGroupRecord.AddEscherRecord(escherContainerRecord);
					int num2 = this.FindFirstRecordLocBySid(140);
					this.Records.Insert(num2 + 1, drawingGroupRecord);
					return;
				}
				DrawingGroupRecord drawingGroupRecord2 = new DrawingGroupRecord();
				drawingGroupRecord2.AddEscherRecord(escherContainerRecord);
				this.Records[num] = drawingGroupRecord2;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x0003386B File Offset: 0x00031A6B
		public WindowOneRecord WindowOne
		{
			get
			{
				return this.windowOne;
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00033873 File Offset: 0x00031A73
		public void RemoveFontRecord(FontRecord rec)
		{
			this.records.Remove(rec);
			this.numfonts--;
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0003388F File Offset: 0x00031A8F
		public void RemoveExFormatRecord(ExtendedFormatRecord rec)
		{
			this.records.Remove(rec);
			this.numxfs--;
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x000338AC File Offset: 0x00031AAC
		public void RemoveExFormatRecord(int index)
		{
			int pos = this.records.Xfpos - (this.numxfs - 1) + index;
			this.records.Remove(pos);
			this.numxfs--;
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x000338EA File Offset: 0x00031AEA
		public EscherBSERecord GetBSERecord(int pictureIndex)
		{
			return (EscherBSERecord)this.escherBSERecords[pictureIndex - 1];
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x00033900 File Offset: 0x00031B00
		public int AddBSERecord(EscherBSERecord e)
		{
			this.CreateDrawingGroup();
			this.escherBSERecords.Add(e);
			int index = this.FindFirstRecordLocBySid(235);
			DrawingGroupRecord drawingGroupRecord = (DrawingGroupRecord)this.Records[index];
			EscherContainerRecord escherContainerRecord = (EscherContainerRecord)drawingGroupRecord.GetEscherRecord(0);
			EscherContainerRecord escherContainerRecord2;
			if (escherContainerRecord.GetChild(1).RecordId == -4095)
			{
				escherContainerRecord2 = (EscherContainerRecord)escherContainerRecord.GetChild(1);
			}
			else
			{
				escherContainerRecord2 = new EscherContainerRecord();
				escherContainerRecord2.RecordId = -4095;
				List<EscherRecord> childRecords = escherContainerRecord.ChildRecords;
				childRecords.Insert(1, escherContainerRecord2);
				escherContainerRecord.ChildRecords = childRecords;
			}
			escherContainerRecord2.Options = (short)(this.escherBSERecords.Count << 4 | 15);
			escherContainerRecord2.AddChildRecord(e);
			return this.escherBSERecords.Count;
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x000339C0 File Offset: 0x00031BC0
		public DrawingManager2 DrawingManager
		{
			get
			{
				return this.drawingManager;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x000339C8 File Offset: 0x00031BC8
		public WriteProtectRecord WriteProtect
		{
			get
			{
				if (this.writeProtect == null)
				{
					this.writeProtect = new WriteProtectRecord();
					int num = 0;
					while (num < this.records.Count && !(this.records[num] is BOFRecord))
					{
						num++;
					}
					this.records.Add(num + 1, this.writeProtect);
				}
				return this.writeProtect;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x00033A30 File Offset: 0x00031C30
		public WriteAccessRecord WriteAccess
		{
			get
			{
				if (this.writeAccess == null)
				{
					this.writeAccess = (WriteAccessRecord)InternalWorkbook.CreateWriteAccess();
					int num = 0;
					while (num < this.records.Count && !(this.records[num] is InterfaceEndRecord))
					{
						num++;
					}
					this.records.Add(num + 1, this.writeAccess);
				}
				return this.writeAccess;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x00033A9C File Offset: 0x00031C9C
		public FileSharingRecord FileSharing
		{
			get
			{
				if (this.fileShare == null)
				{
					this.fileShare = new FileSharingRecord();
					int num = 0;
					while (num < this.records.Count && !(this.records[num] is WriteAccessRecord))
					{
						num++;
					}
					this.records.Add(num + 1, this.fileShare);
				}
				return this.fileShare;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x00033B04 File Offset: 0x00031D04
		public bool IsWriteProtected
		{
			get
			{
				if (this.fileShare == null)
				{
					return false;
				}
				FileSharingRecord fileSharing = this.FileSharing;
				return fileSharing.ReadOnly == 1;
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00033B2C File Offset: 0x00031D2C
		public void WriteProtectWorkbook(string password, string username)
		{
			FileSharingRecord fileSharing = this.FileSharing;
			WriteAccessRecord writeAccessRecord = this.WriteAccess;
			fileSharing.ReadOnly = 1;
			fileSharing.Password = FileSharingRecord.HashPassword(password);
			fileSharing.Username = username;
			writeAccessRecord.Username = username;
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x00033B68 File Offset: 0x00031D68
		public void UnwriteProtectWorkbook()
		{
			this.records.Remove(this.fileShare);
			this.records.Remove(this.WriteProtect);
			this.fileShare = null;
			this.writeProtect = null;
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x00033B9A File Offset: 0x00031D9A
		public string ResolveNameXText(int reFindex, int definedNameIndex)
		{
			return this.linkTable.ResolveNameXText(reFindex, definedNameIndex, this);
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00033BAC File Offset: 0x00031DAC
		public NameRecord CloneFilter(int filterDbNameIndex, int newSheetIndex)
		{
			NameRecord nameRecord = this.GetNameRecord(filterDbNameIndex);
			int externSheetIndex = this.CheckExternSheet(newSheetIndex);
			Ptg[] nameDefinition = nameRecord.NameDefinition;
			for (int i = 0; i < nameDefinition.Length; i++)
			{
				Ptg ptg = nameDefinition[i];
				if (ptg is Area3DPtg)
				{
					Area3DPtg area3DPtg = (Area3DPtg)((OperandPtg)ptg).Copy();
					area3DPtg.ExternSheetIndex = externSheetIndex;
					nameDefinition[i] = area3DPtg;
				}
				else if (ptg is Ref3DPtg)
				{
					Ref3DPtg ref3DPtg = (Ref3DPtg)((OperandPtg)ptg).Copy();
					ref3DPtg.ExternSheetIndex = externSheetIndex;
					nameDefinition[i] = ref3DPtg;
				}
			}
			NameRecord nameRecord2 = this.CreateBuiltInName(13, newSheetIndex + 1);
			nameRecord2.NameDefinition = nameDefinition;
			nameRecord2.IsHiddenName = true;
			return nameRecord2;
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00033C58 File Offset: 0x00031E58
		public void UpdateNamesAfterCellShift(FormulaShifter shifter)
		{
			for (int i = 0; i < this.NumNames; i++)
			{
				NameRecord nameRecord = this.GetNameRecord(i);
				Ptg[] nameDefinition = nameRecord.NameDefinition;
				if (shifter.AdjustFormula(nameDefinition, nameRecord.SheetNumber))
				{
					nameRecord.NameDefinition = nameDefinition;
				}
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000D23 RID: 3363 RVA: 0x00033C9C File Offset: 0x00031E9C
		public RecalcIdRecord RecalcId
		{
			get
			{
				RecalcIdRecord recalcIdRecord = (RecalcIdRecord)this.FindFirstRecordBySid(449);
				if (recalcIdRecord == null)
				{
					recalcIdRecord = new RecalcIdRecord();
					int num = this.FindFirstRecordLocBySid(140);
					this.records.Add(num + 1, recalcIdRecord);
				}
				return recalcIdRecord;
			}
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00033CDF File Offset: 0x00031EDF
		public bool ChangeExternalReference(string oldUrl, string newUrl)
		{
			return this.linkTable.ChangeExternalReference(oldUrl, newUrl);
		}

		// Token: 0x040007FE RID: 2046
		private const int MAX_SENSITIVE_SHEET_NAME_LEN = 31;

		// Token: 0x040007FF RID: 2047
		private const short CODEPAGE = 1200;

		// Token: 0x04000800 RID: 2048
		[NonSerialized]
		protected WorkbookRecordList records = new WorkbookRecordList();

		// Token: 0x04000801 RID: 2049
		[NonSerialized]
		protected SSTRecord sst;

		// Token: 0x04000802 RID: 2050
		[NonSerialized]
		private LinkTable linkTable;

		// Token: 0x04000803 RID: 2051
		protected List<BoundSheetRecord> boundsheets;

		// Token: 0x04000804 RID: 2052
		protected List<FormatRecord> formats;

		// Token: 0x04000805 RID: 2053
		protected List<HyperlinkRecord> hyperlinks;

		// Token: 0x04000806 RID: 2054
		protected int numxfs;

		// Token: 0x04000807 RID: 2055
		protected int numfonts;

		// Token: 0x04000808 RID: 2056
		private int maxformatid = -1;

		// Token: 0x04000809 RID: 2057
		private bool uses1904datewindowing;

		// Token: 0x0400080A RID: 2058
		[NonSerialized]
		private DrawingManager2 drawingManager;

		// Token: 0x0400080B RID: 2059
		private IList escherBSERecords;

		// Token: 0x0400080C RID: 2060
		[NonSerialized]
		private WindowOneRecord windowOne;

		// Token: 0x0400080D RID: 2061
		[NonSerialized]
		private FileSharingRecord fileShare;

		// Token: 0x0400080E RID: 2062
		[NonSerialized]
		private WriteAccessRecord writeAccess;

		// Token: 0x0400080F RID: 2063
		[NonSerialized]
		private WriteProtectRecord writeProtect;

		// Token: 0x04000810 RID: 2064
		private Dictionary<string, NameCommentRecord> commentRecords;
	}
}
