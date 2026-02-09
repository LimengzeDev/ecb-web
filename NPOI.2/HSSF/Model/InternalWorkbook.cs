using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.Util;
using NPOI.SS.Formula;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000229 RID: 553
	[Serializable]
	public class InternalWorkbook : Model, IDisposable
	{
		// Token: 0x060013E9 RID: 5097 RVA: 0x000344C4 File Offset: 0x000326C4
		public void Dispose()
		{
			if (this.linkTable != null)
			{
				this.linkTable.Dispose();
			}
			if (this.records != null)
			{
				this.records.Dispose();
			}
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x00034540 File Offset: 0x00032740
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
					IL_2F4:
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
						internalWorkbook.windowOne = (WindowOneRecord)internalWorkbook.CreateWindowOne();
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
							goto IL_2AA;
						}
						switch (sid2)
						{
						case 23:
							throw new Exception("Extern sheet is part of LinkTable");
						case 24:
							goto IL_1E9;
						default:
							if (sid2 != 34)
							{
								goto IL_2AA;
							}
							internalWorkbook.uses1904datewindowing = (((DateWindow1904Record)record).Windowing == 1);
							goto IL_2AA;
						}
					}
					else if (sid2 <= 61)
					{
						if (sid2 == 49)
						{
							internalWorkbook.records.Fontpos = i;
							internalWorkbook.numfonts++;
							goto IL_2AA;
						}
						if (sid2 != 61)
						{
							goto IL_2AA;
						}
						internalWorkbook.windowOne = (WindowOneRecord)record;
						goto IL_2AA;
					}
					else
					{
						if (sid2 == 64)
						{
							internalWorkbook.records.Backuppos = i;
							goto IL_2AA;
						}
						switch (sid2)
						{
						case 91:
							internalWorkbook.fileShare = (FileSharingRecord)record;
							goto IL_2AA;
						case 92:
							internalWorkbook.writeAccess = (WriteAccessRecord)record;
							goto IL_2AA;
						default:
							goto IL_2AA;
						}
					}
				}
				else if (sid2 <= 224)
				{
					switch (sid2)
					{
					case 133:
						internalWorkbook.boundsheets.Add((BoundSheetRecord)record);
						internalWorkbook.records.Bspos = i;
						goto IL_2AA;
					case 134:
						internalWorkbook.writeProtect = (WriteProtectRecord)record;
						goto IL_2AA;
					default:
						if (sid2 == 146)
						{
							internalWorkbook.records.Palettepos = i;
							goto IL_2AA;
						}
						if (sid2 != 224)
						{
							goto IL_2AA;
						}
						internalWorkbook.records.Xfpos = i;
						internalWorkbook.numxfs++;
						goto IL_2AA;
					}
				}
				else if (sid2 <= 317)
				{
					if (sid2 == 252)
					{
						internalWorkbook.sst = (SSTRecord)record;
						goto IL_2AA;
					}
					if (sid2 != 317)
					{
						goto IL_2AA;
					}
					internalWorkbook.records.Tabpos = i;
					goto IL_2AA;
				}
				else
				{
					if (sid2 == 430)
					{
						goto IL_1E9;
					}
					if (sid2 != 1054)
					{
						goto IL_2AA;
					}
					internalWorkbook.formats.Add((FormatRecord)record);
					internalWorkbook.maxformatid = ((internalWorkbook.maxformatid >= ((FormatRecord)record).GetIndexCode()) ? internalWorkbook.maxformatid : ((FormatRecord)record).GetIndexCode());
					goto IL_2AA;
				}
				IL_2B1:
				i++;
				continue;
				IL_1E9:
				internalWorkbook.linkTable = new LinkTable(recs, i, internalWorkbook.records);
				i += internalWorkbook.linkTable.RecordCount - 1;
				goto IL_2B1;
				IL_2AA:
				list.Add(record);
				goto IL_2B1;
			}
			goto IL_2F4;
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x00034864 File Offset: 0x00032A64
		public static InternalWorkbook CreateWorkbook()
		{
			InternalWorkbook internalWorkbook = new InternalWorkbook();
			List<Record> list = new List<Record>(30);
			internalWorkbook.records.Records = list;
			List<FormatRecord> list2 = new List<FormatRecord>(8);
			list.Add(internalWorkbook.CreateBOF());
			list.Add(internalWorkbook.CreateInterfaceHdr());
			list.Add(internalWorkbook.CreateMMS());
			list.Add(internalWorkbook.CreateInterfaceEnd());
			list.Add(internalWorkbook.CreateWriteAccess());
			list.Add(internalWorkbook.CreateCodepage());
			list.Add(internalWorkbook.CreateDSF());
			list.Add(internalWorkbook.CreateTabId());
			internalWorkbook.records.Tabpos = list.Count - 1;
			list.Add(internalWorkbook.CreateFnGroupCount());
			list.Add(internalWorkbook.CreateWindowProtect());
			list.Add(internalWorkbook.CreateProtect());
			internalWorkbook.records.Protpos = list.Count - 1;
			list.Add(internalWorkbook.CreatePassword());
			list.Add(internalWorkbook.CreateProtectionRev4());
			list.Add(internalWorkbook.CreatePasswordRev4());
			internalWorkbook.windowOne = (WindowOneRecord)internalWorkbook.CreateWindowOne();
			list.Add(internalWorkbook.windowOne);
			list.Add(internalWorkbook.CreateBackup());
			internalWorkbook.records.Backuppos = list.Count - 1;
			list.Add(internalWorkbook.CreateHideObj());
			list.Add(internalWorkbook.CreateDateWindow1904());
			list.Add(internalWorkbook.CreatePrecision());
			list.Add(internalWorkbook.CreateRefreshAll());
			list.Add(internalWorkbook.CreateBookBool());
			list.Add(internalWorkbook.CreateFont());
			list.Add(internalWorkbook.CreateFont());
			list.Add(internalWorkbook.CreateFont());
			list.Add(internalWorkbook.CreateFont());
			internalWorkbook.records.Fontpos = list.Count - 1;
			internalWorkbook.numfonts = 4;
			for (int i = 0; i <= 7; i++)
			{
				Record record = internalWorkbook.CreateFormat(i);
				internalWorkbook.maxformatid = ((internalWorkbook.maxformatid >= ((FormatRecord)record).GetIndexCode()) ? internalWorkbook.maxformatid : ((FormatRecord)record).GetIndexCode());
				list2.Add((FormatRecord)record);
				list.Add(record);
			}
			internalWorkbook.formats = list2;
			for (int j = 0; j < 21; j++)
			{
				list.Add(internalWorkbook.CreateExtendedFormat(j));
				internalWorkbook.numxfs++;
			}
			internalWorkbook.records.Xfpos = list.Count - 1;
			for (int k = 0; k < 6; k++)
			{
				list.Add(internalWorkbook.CreateStyle(k));
			}
			list.Add(internalWorkbook.CreateUseSelFS());
			int num = 1;
			for (int l = 0; l < num; l++)
			{
				BoundSheetRecord item = (BoundSheetRecord)internalWorkbook.CreateBoundSheet(l);
				list.Add(item);
				internalWorkbook.boundsheets.Add(item);
				internalWorkbook.records.Bspos = list.Count - 1;
			}
			list.Add(internalWorkbook.CreateCountry());
			for (int m = 0; m < num; m++)
			{
				internalWorkbook.OrCreateLinkTable.CheckExternSheet(m);
			}
			internalWorkbook.sst = (SSTRecord)internalWorkbook.CreateSST();
			list.Add(internalWorkbook.sst);
			list.Add(internalWorkbook.CreateExtendedSST());
			list.Add(internalWorkbook.CreateEOF());
			return internalWorkbook;
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x00034B97 File Offset: 0x00032D97
		public NameRecord GetSpecificBuiltinRecord(byte name, int sheetIndex)
		{
			return this.OrCreateLinkTable.GetSpecificBuiltinRecord(name, sheetIndex);
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x00034BA8 File Offset: 0x00032DA8
		public ExternalSheet GetExternalSheet(int externSheetIndex)
		{
			string[] externalBookAndSheetName = this.linkTable.GetExternalBookAndSheetName(externSheetIndex);
			if (externalBookAndSheetName == null)
			{
				return null;
			}
			return new ExternalSheet(externalBookAndSheetName[0], externalBookAndSheetName[1]);
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x00034BD2 File Offset: 0x00032DD2
		public void RemoveBuiltinRecord(byte name, int sheetIndex)
		{
			this.linkTable.RemoveBuiltinRecord(name, sheetIndex);
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x060013F0 RID: 5104 RVA: 0x00034BE1 File Offset: 0x00032DE1
		public int NumRecords
		{
			get
			{
				return this.records.Count;
			}
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x00034BF0 File Offset: 0x00032DF0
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

		// Token: 0x060013F2 RID: 5106 RVA: 0x00034C74 File Offset: 0x00032E74
		public FontRecord CreateNewFont()
		{
			FontRecord fontRecord = (FontRecord)this.CreateFont();
			this.records.Add(this.records.Fontpos + 1, fontRecord);
			this.records.Fontpos = this.records.Fontpos + 1;
			this.numfonts++;
			return fontRecord;
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x00034CD0 File Offset: 0x00032ED0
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
						ArrayList arrayList = new ArrayList();
						EscherContainerRecord escherContainerRecord = (EscherContainerRecord)obj;
						escherContainerRecord.GetRecordsById(-4086, ref arrayList);
						foreach (object obj2 in arrayList)
						{
							EscherSpRecord escherSpRecord = (EscherSpRecord)obj2;
							int shapeId = this.drawingManager.AllocateShapeId((short)num2, escherDgRecord);
							escherDgRecord.NumShapes--;
							escherSpRecord.ShapeId = shapeId;
						}
					}
				}
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x00034E0B File Offset: 0x0003300B
		public int NumberOfFontRecords
		{
			get
			{
				return this.numfonts;
			}
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x00034E13 File Offset: 0x00033013
		public void SetSheetBof(int sheetIndex, int pos)
		{
			this.CheckSheets(sheetIndex);
			this.GetBoundSheetRec(sheetIndex).PositionOfBof = pos;
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x00034E29 File Offset: 0x00033029
		public BackupRecord BackupRecord
		{
			get
			{
				return (BackupRecord)this.records[this.records.Backuppos];
			}
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x00034E48 File Offset: 0x00033048
		public void SetSheetName(int sheetnum, string sheetname)
		{
			this.CheckSheets(sheetnum);
			BoundSheetRecord boundSheetRecord = this.boundsheets[sheetnum];
			boundSheetRecord.Sheetname = sheetname;
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x00034E70 File Offset: 0x00033070
		private BoundSheetRecord GetBoundSheetRec(int sheetIndex)
		{
			return this.boundsheets[sheetIndex];
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x00034E80 File Offset: 0x00033080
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
					if (text.Equals(text2, StringComparison.InvariantCultureIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x00034EF0 File Offset: 0x000330F0
		public void SetSheetName(int sheetnum, string sheetname, short encoding)
		{
			this.CheckSheets(sheetnum);
			BoundSheetRecord boundSheetRecord = this.boundsheets[sheetnum];
			boundSheetRecord.Sheetname = sheetname;
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x00034F18 File Offset: 0x00033118
		public void SetSheetOrder(string sheetname, int pos)
		{
			int sheetIndex = this.GetSheetIndex(sheetname);
			BoundSheetRecord item = this.boundsheets[sheetIndex];
			this.boundsheets.RemoveAt(sheetIndex);
			this.boundsheets.Insert(pos, item);
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x00034F53 File Offset: 0x00033153
		public string GetSheetName(int sheetIndex)
		{
			return this.GetBoundSheetRec(sheetIndex).Sheetname;
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x00034F61 File Offset: 0x00033161
		public bool IsSheetHidden(int sheetnum)
		{
			return this.GetBoundSheetRec(sheetnum).IsHidden;
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x00034F6F File Offset: 0x0003316F
		public bool IsSheetVeryHidden(int sheetnum)
		{
			return this.GetBoundSheetRec(sheetnum).IsVeryHidden;
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x00034F80 File Offset: 0x00033180
		public void SetSheetHidden(int sheetnum, bool hidden)
		{
			BoundSheetRecord boundSheetRecord = this.boundsheets[sheetnum];
			boundSheetRecord.IsHidden = hidden;
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x00034FA4 File Offset: 0x000331A4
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

		// Token: 0x06001401 RID: 5121 RVA: 0x00034FFC File Offset: 0x000331FC
		public int GetSheetIndex(string name)
		{
			int result = -1;
			for (int i = 0; i < this.boundsheets.Count; i++)
			{
				string sheetName = this.GetSheetName(i);
				if (sheetName.Equals(name, StringComparison.InvariantCultureIgnoreCase))
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x00035038 File Offset: 0x00033238
		private void CheckSheets(int sheetnum)
		{
			if (this.boundsheets.Count <= sheetnum)
			{
				if (this.boundsheets.Count + 1 <= sheetnum)
				{
					throw new Exception("Sheet number out of bounds!");
				}
				BoundSheetRecord boundSheetRecord = (BoundSheetRecord)this.CreateBoundSheet(sheetnum);
				this.records.Add(this.records.Bspos + 1, boundSheetRecord);
				this.records.Bspos = this.records.Bspos + 1;
				this.boundsheets.Add(boundSheetRecord);
				this.OrCreateLinkTable.CheckExternSheet(sheetnum);
				this.FixTabIdRecord();
			}
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x000350CC File Offset: 0x000332CC
		public void RemoveSheet(int sheetnum)
		{
			if (this.boundsheets.Count > sheetnum)
			{
				this.records.Remove(this.records.Bspos - (this.boundsheets.Count - 1) + sheetnum);
				this.boundsheets.RemoveAt(sheetnum);
				this.FixTabIdRecord();
			}
			int num = sheetnum + 1;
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
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x00035168 File Offset: 0x00033368
		private void FixTabIdRecord()
		{
			TabIdRecord tabIdRecord = (TabIdRecord)this.records[this.records.Tabpos];
			short[] array = new short[this.boundsheets.Count];
			short num = 0;
			while ((int)num < array.Length)
			{
				array[(int)num] = num;
				num += 1;
			}
			tabIdRecord.SetTabIdArray(array);
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001405 RID: 5125 RVA: 0x000351BC File Offset: 0x000333BC
		public int NumSheets
		{
			get
			{
				return this.boundsheets.Count;
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x000351C9 File Offset: 0x000333C9
		public int NumExFormats
		{
			get
			{
				return this.numxfs;
			}
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x000351D4 File Offset: 0x000333D4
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

		// Token: 0x06001408 RID: 5128 RVA: 0x00035234 File Offset: 0x00033434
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
						if ((int)styleRecord.Index == xfIndex)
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

		// Token: 0x06001409 RID: 5129 RVA: 0x00035298 File Offset: 0x00033498
		public ExtendedFormatRecord GetExFormatAt(int index)
		{
			int num = this.records.Xfpos - (this.numxfs - 1);
			num += index;
			return (ExtendedFormatRecord)this.records[num];
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x000352D4 File Offset: 0x000334D4
		public ExtendedFormatRecord CreateCellXF()
		{
			ExtendedFormatRecord extendedFormatRecord = this.CreateExtendedFormat();
			this.records.Add(this.records.Xfpos + 1, extendedFormatRecord);
			this.records.Xfpos = this.records.Xfpos + 1;
			this.numxfs++;
			return extendedFormatRecord;
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x00035328 File Offset: 0x00033528
		public int AddSSTString(UnicodeString str)
		{
			if (this.sst == null)
			{
				this.InsertSST();
			}
			return this.sst.AddString(str);
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x00035344 File Offset: 0x00033544
		public UnicodeString GetSSTString(int str)
		{
			if (this.sst == null)
			{
				this.InsertSST();
			}
			return this.sst.GetString(str);
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x00035370 File Offset: 0x00033570
		public void InsertSST()
		{
			this.sst = (SSTRecord)this.CreateSST();
			this.records.Add(this.records.Count - 1, this.CreateExtendedSST());
			this.records.Add(this.records.Count - 2, this.sst);
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x000353CC File Offset: 0x000335CC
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

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x0600140F RID: 5135 RVA: 0x000354BC File Offset: 0x000336BC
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

		// Token: 0x06001410 RID: 5136 RVA: 0x00035540 File Offset: 0x00033740
		protected Record CreateBOF()
		{
			return new BOFRecord
			{
				Version = 1536,
				Type = 5,
				Build = 4307,
				BuildYear = 1996,
				HistoryBitMask = 65,
				RequiredVersion = 6
			};
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x0003558C File Offset: 0x0003378C
		protected Record CreateInterfaceHdr()
		{
			return new InterfaceHdrRecord
			{
				Codepage = InternalWorkbook.CODEPAGE
			};
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x000355AC File Offset: 0x000337AC
		protected Record CreateMMS()
		{
			MMSRecord mmsrecord = new MMSRecord();
			mmsrecord.SetAddMenuCount(0);
			mmsrecord.SetDelMenuCount(0);
			return mmsrecord;
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x000355CE File Offset: 0x000337CE
		protected Record CreateInterfaceEnd()
		{
			return new InterfaceEndRecord();
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x000355D8 File Offset: 0x000337D8
		protected Record CreateWriteAccess()
		{
			WriteAccessRecord writeAccessRecord = new WriteAccessRecord();
			try
			{
				writeAccessRecord.Username = Environment.UserName;
			}
			catch (AccessViolationException)
			{
				writeAccessRecord.Username = "POI";
			}
			return writeAccessRecord;
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x00035618 File Offset: 0x00033818
		protected Record CreateCodepage()
		{
			return new CodepageRecord
			{
				Codepage = InternalWorkbook.CODEPAGE
			};
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x00035638 File Offset: 0x00033838
		protected Record CreateDSF()
		{
			return new DSFRecord
			{
				Dsf = 0
			};
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x00035654 File Offset: 0x00033854
		protected Record CreateTabId()
		{
			TabIdRecord tabIdRecord = new TabIdRecord();
			short[] array = new short[1];
			short[] tabIdArray = array;
			tabIdRecord.SetTabIdArray(tabIdArray);
			return tabIdRecord;
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x00035678 File Offset: 0x00033878
		protected Record CreateFnGroupCount()
		{
			return new FnGroupCountRecord
			{
				Count = 14
			};
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x00035694 File Offset: 0x00033894
		protected Record CreateWindowProtect()
		{
			return new WindowProtectRecord
			{
				Protect = false
			};
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x000356AF File Offset: 0x000338AF
		protected ProtectRecord CreateProtect()
		{
			return new ProtectRecord(false);
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x000356B7 File Offset: 0x000338B7
		protected Record CreatePassword()
		{
			return new PasswordRecord(0);
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x000356BF File Offset: 0x000338BF
		protected ProtectionRev4Record CreateProtectionRev4()
		{
			return new ProtectionRev4Record(false);
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x000356C7 File Offset: 0x000338C7
		protected Record CreatePasswordRev4()
		{
			return new PasswordRev4Record(0);
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x000356D0 File Offset: 0x000338D0
		protected Record CreateWindowOne()
		{
			return new WindowOneRecord
			{
				HorizontalHold = 360,
				VerticalHold = 270,
				Width = 14940,
				Height = 9150,
				Options = 56,
				SelectedTab = 0,
				DisplayedTab = 0,
				NumSelectedTabs = 1,
				TabWidthRatio = 600
			};
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x00035738 File Offset: 0x00033938
		protected Record CreateBackup()
		{
			return new BackupRecord
			{
				Backup = 0
			};
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x00035754 File Offset: 0x00033954
		protected Record CreateHideObj()
		{
			HideObjRecord hideObjRecord = new HideObjRecord();
			hideObjRecord.SetHideObj(0);
			return hideObjRecord;
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x00035770 File Offset: 0x00033970
		protected Record CreateDateWindow1904()
		{
			return new DateWindow1904Record
			{
				Windowing = 0
			};
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x0003578C File Offset: 0x0003398C
		protected Record CreatePrecision()
		{
			return new PrecisionRecord
			{
				FullPrecision = true
			};
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x000357A8 File Offset: 0x000339A8
		protected Record CreateRefreshAll()
		{
			return new RefreshAllRecord
			{
				RefreshAll = false
			};
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x000357C4 File Offset: 0x000339C4
		protected Record CreateBookBool()
		{
			return new BookBoolRecord
			{
				SaveLinkValues = 0
			};
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x000357E0 File Offset: 0x000339E0
		protected Record CreateFont()
		{
			return new FontRecord
			{
				FontHeight = 200,
				Attributes = 0,
				ColorPaletteIndex = short.MaxValue,
				BoldWeight = 400,
				FontNameLength = 5,
				FontName = "Arial"
			};
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x00035830 File Offset: 0x00033A30
		protected Record CreateFormat(int id)
		{
			FormatRecord formatRecord = new FormatRecord();
			switch (id)
			{
			case 0:
				formatRecord.SetIndexCode(5);
				formatRecord.SetFormatStringLength(23);
				formatRecord.SetFormatString("\"$\"#,##0_);\\(\"$\"#,##0\\)");
				break;
			case 1:
				formatRecord.SetIndexCode(6);
				formatRecord.SetFormatStringLength(28);
				formatRecord.SetFormatString("\"$\"#,##0_);[Red]\\(\"$\"#,##0\\)");
				break;
			case 2:
				formatRecord.SetIndexCode(7);
				formatRecord.SetFormatStringLength(29);
				formatRecord.SetFormatString("\"$\"#,##0.00_);\\(\"$\"#,##0.00\\)");
				break;
			case 3:
				formatRecord.SetIndexCode(8);
				formatRecord.SetFormatStringLength(34);
				formatRecord.SetFormatString("\"$\"#,##0.00_);[Red]\\(\"$\"#,##0.00\\)");
				break;
			case 4:
				formatRecord.SetIndexCode(42);
				formatRecord.SetFormatStringLength(50);
				formatRecord.SetFormatString("_(\"$\"* #,##0_);_(\"$\"* \\(#,##0\\);_(\"$\"* \"-\"_);_(@_)");
				break;
			case 5:
				formatRecord.SetIndexCode(41);
				formatRecord.SetFormatStringLength(41);
				formatRecord.SetFormatString("_(* #,##0_);_(* \\(#,##0\\);_(* \"-\"_);_(@_)");
				break;
			case 6:
				formatRecord.SetIndexCode(44);
				formatRecord.SetFormatStringLength(58);
				formatRecord.SetFormatString("_(\"$\"* #,##0.00_);_(\"$\"* \\(#,##0.00\\);_(\"$\"* \"-\"??_);_(@_)");
				break;
			case 7:
				formatRecord.SetIndexCode(43);
				formatRecord.SetFormatStringLength(49);
				formatRecord.SetFormatString("_(* #,##0.00_);_(* \\(#,##0.00\\);_(* \"-\"??_);_(@_)");
				break;
			}
			return formatRecord;
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x0003595C File Offset: 0x00033B5C
		protected Record CreateExtendedFormat(int id)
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

		// Token: 0x06001428 RID: 5160 RVA: 0x000361C4 File Offset: 0x000343C4
		protected ExtendedFormatRecord CreateExtendedFormat()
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
				TopBorderPaletteIdx = HSSFColor.BLACK.index,
				BottomBorderPaletteIdx = HSSFColor.BLACK.index,
				LeftBorderPaletteIdx = HSSFColor.BLACK.index,
				RightBorderPaletteIdx = HSSFColor.BLACK.index
			};
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x00036248 File Offset: 0x00034448
		public StyleRecord CreateStyleRecord(int xfIndex)
		{
			StyleRecord styleRecord = new StyleRecord();
			styleRecord.Index = (short)xfIndex;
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

		// Token: 0x0600142A RID: 5162 RVA: 0x000362C8 File Offset: 0x000344C8
		protected Record CreateStyle(int id)
		{
			StyleRecord styleRecord = new StyleRecord();
			switch (id)
			{
			case 0:
				styleRecord.Index = -32752;
				styleRecord.Builtin = 3;
				styleRecord.OutlineStyleLevel = byte.MaxValue;
				break;
			case 1:
				styleRecord.Index = -32751;
				styleRecord.Builtin = 6;
				styleRecord.OutlineStyleLevel = byte.MaxValue;
				break;
			case 2:
				styleRecord.Index = -32750;
				styleRecord.Builtin = 4;
				styleRecord.OutlineStyleLevel = byte.MaxValue;
				break;
			case 3:
				styleRecord.Index = -32749;
				styleRecord.Builtin = 7;
				styleRecord.OutlineStyleLevel = byte.MaxValue;
				break;
			case 4:
				styleRecord.Index = short.MinValue;
				styleRecord.Builtin = 0;
				styleRecord.OutlineStyleLevel = byte.MaxValue;
				break;
			case 5:
				styleRecord.Index = -32748;
				styleRecord.Builtin = 5;
				styleRecord.OutlineStyleLevel = byte.MaxValue;
				break;
			}
			return styleRecord;
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x000363BC File Offset: 0x000345BC
		protected PaletteRecord CreatePalette()
		{
			return new PaletteRecord();
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x000363C4 File Offset: 0x000345C4
		protected Record CreateUseSelFS()
		{
			UseSelFSRecord useSelFSRecord = new UseSelFSRecord();
			useSelFSRecord.SetFlag(0);
			return useSelFSRecord;
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x000363DF File Offset: 0x000345DF
		protected Record CreateBoundSheet(int id)
		{
			return new BoundSheetRecord("Sheet" + (id + 1));
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x000363F8 File Offset: 0x000345F8
		protected Record CreateCountry()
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

		// Token: 0x0600142F RID: 5167 RVA: 0x0003643E File Offset: 0x0003463E
		protected Record CreateSST()
		{
			return new SSTRecord();
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x00036448 File Offset: 0x00034648
		protected Record CreateExtendedSST()
		{
			return new ExtSSTRecord
			{
				NumStringsPerBucket = 8
			};
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x00036463 File Offset: 0x00034663
		protected Record CreateEOF()
		{
			return new EOFRecord();
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x0003646A File Offset: 0x0003466A
		private LinkTable OrCreateLinkTable
		{
			get
			{
				if (this.linkTable == null)
				{
					this.linkTable = new LinkTable((short)this.NumSheets, this.records);
				}
				return this.linkTable;
			}
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x00036494 File Offset: 0x00034694
		public string FindSheetNameFromExternSheet(int externSheetIndex)
		{
			int indexToInternalSheet = this.linkTable.GetIndexToInternalSheet(externSheetIndex);
			if (indexToInternalSheet < 0)
			{
				return "";
			}
			if (indexToInternalSheet >= this.boundsheets.Count)
			{
				return "";
			}
			return this.GetSheetName(indexToInternalSheet);
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x000364D3 File Offset: 0x000346D3
		public int GetSheetIndexFromExternSheetIndex(int externSheetNumber)
		{
			return this.linkTable.GetSheetIndexFromExternSheetIndex(externSheetNumber);
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x000364E1 File Offset: 0x000346E1
		public int CheckExternSheet(int sheetNumber)
		{
			return this.OrCreateLinkTable.CheckExternSheet(sheetNumber);
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x000364EF File Offset: 0x000346EF
		public int GetExternalSheetIndex(string workbookName, string sheetName)
		{
			return this.OrCreateLinkTable.GetExternalSheetIndex(workbookName, sheetName);
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001437 RID: 5175 RVA: 0x000364FE File Offset: 0x000346FE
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

		// Token: 0x06001438 RID: 5176 RVA: 0x00036515 File Offset: 0x00034715
		public NameXPtg GetNameXPtg(string name)
		{
			return this.OrCreateLinkTable.GetNameXPtg(name);
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x00036523 File Offset: 0x00034723
		public NameRecord GetNameRecord(int index)
		{
			return this.linkTable.GetNameRecord(index);
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x00036531 File Offset: 0x00034731
		public NameRecord CreateName()
		{
			return this.AddName(new NameRecord());
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x0003653E File Offset: 0x0003473E
		public NameRecord AddName(NameRecord name)
		{
			this.OrCreateLinkTable.AddName(name);
			return name;
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x00036550 File Offset: 0x00034750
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

		// Token: 0x0600143D RID: 5181 RVA: 0x00036598 File Offset: 0x00034798
		public void RemoveName(int namenum)
		{
			if (this.linkTable.NumNames > namenum)
			{
				int num = this.FindFirstRecordLocBySid(24);
				this.records.Remove(num + namenum);
				this.linkTable.RemoveName(namenum);
			}
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x000365D8 File Offset: 0x000347D8
		public short GetFormat(string format, bool CreateIfNotFound)
		{
			foreach (object obj in this.formats)
			{
				FormatRecord formatRecord = (FormatRecord)obj;
				if (formatRecord.GetFormatString().Equals(format))
				{
					return formatRecord.GetIndexCode();
				}
			}
			if (CreateIfNotFound)
			{
				return this.CreateFormat(format);
			}
			return -1;
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x0003662D File Offset: 0x0003482D
		public List<FormatRecord> Formats
		{
			get
			{
				return this.formats;
			}
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x00036638 File Offset: 0x00034838
		public short CreateFormat(string format)
		{
			FormatRecord formatRecord = new FormatRecord();
			this.maxformatid = ((this.maxformatid >= 164) ? (this.maxformatid + 1) : 164);
			formatRecord.SetIndexCode(this.maxformatid);
			formatRecord.SetFormatStringLength((byte)format.Length);
			formatRecord.SetFormatString(format);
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

		// Token: 0x06001441 RID: 5185 RVA: 0x000366EC File Offset: 0x000348EC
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

		// Token: 0x06001442 RID: 5186 RVA: 0x00036728 File Offset: 0x00034928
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

		// Token: 0x06001443 RID: 5187 RVA: 0x0003676C File Offset: 0x0003496C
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

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x000367B1 File Offset: 0x000349B1
		public IList Hyperlinks
		{
			get
			{
				return this.hyperlinks;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001445 RID: 5189 RVA: 0x000367B9 File Offset: 0x000349B9
		public IList Records
		{
			get
			{
				return this.records.Records;
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001446 RID: 5190 RVA: 0x000367C6 File Offset: 0x000349C6
		public bool IsUsing1904DateWindowing
		{
			get
			{
				return this.uses1904datewindowing;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001447 RID: 5191 RVA: 0x000367D0 File Offset: 0x000349D0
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
					paletteRecord = this.CreatePalette();
					this.records.Add(1, paletteRecord);
					this.records.Palettepos = 1;
				}
				return paletteRecord;
			}
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x00036844 File Offset: 0x00034A44
		public void FindDrawingGroup()
		{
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
						foreach (object obj2 in escherContainer.ChildRecords)
						{
							if (obj2 is EscherDggRecord)
							{
								escherDggRecord = (EscherDggRecord)obj2;
							}
						}
						if (escherDggRecord != null)
						{
							this.drawingManager = new DrawingManager2(escherDggRecord);
							return;
						}
					}
				}
			}
			int num = this.FindFirstRecordLocBySid(235);
			if (num != -1)
			{
				DrawingGroupRecord drawingGroupRecord2 = (DrawingGroupRecord)this.records[num];
				EscherDggRecord escherDggRecord2 = null;
				foreach (object obj3 in drawingGroupRecord2.EscherRecords)
				{
					if (obj3 is EscherDggRecord)
					{
						escherDggRecord2 = (EscherDggRecord)obj3;
					}
				}
				if (escherDggRecord2 != null)
				{
					this.drawingManager = new DrawingManager2(escherDggRecord2);
				}
			}
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x00036948 File Offset: 0x00034B48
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

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x0600144A RID: 5194 RVA: 0x00036B4B File Offset: 0x00034D4B
		public WindowOneRecord WindowOne
		{
			get
			{
				return this.windowOne;
			}
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x00036B53 File Offset: 0x00034D53
		public void RemoveFontRecord(FontRecord rec)
		{
			this.records.Remove(rec);
			this.numfonts--;
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x00036B6F File Offset: 0x00034D6F
		public void RemoveExFormatRecord(ExtendedFormatRecord rec)
		{
			this.records.Remove(rec);
			this.numxfs--;
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x00036B8B File Offset: 0x00034D8B
		public EscherBSERecord GetBSERecord(int pictureIndex)
		{
			return (EscherBSERecord)this.escherBSERecords[pictureIndex - 1];
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x00036BA0 File Offset: 0x00034DA0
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
				escherContainerRecord.ChildRecords.Insert(1, escherContainerRecord2);
			}
			escherContainerRecord2.Options = (short)(this.escherBSERecords.Count << 4 | 15);
			escherContainerRecord2.AddChildRecord(e);
			return this.escherBSERecords.Count;
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x00036C54 File Offset: 0x00034E54
		public DrawingManager2 DrawingManager
		{
			get
			{
				return this.drawingManager;
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x00036C5C File Offset: 0x00034E5C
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

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001451 RID: 5201 RVA: 0x00036CC4 File Offset: 0x00034EC4
		public WriteAccessRecord WriteAccess
		{
			get
			{
				if (this.writeAccess == null)
				{
					this.writeAccess = (WriteAccessRecord)this.CreateWriteAccess();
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

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x00036D30 File Offset: 0x00034F30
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

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x00036D98 File Offset: 0x00034F98
		public bool IsWriteProtected
		{
			get
			{
				if (this.fileShare == null)
				{
					return false;
				}
				FileSharingRecord fileSharing = this.FileSharing;
				return fileSharing.IsReadOnly == 1;
			}
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x00036DC0 File Offset: 0x00034FC0
		public void WriteProtectWorkbook(string password, string username)
		{
			FileSharingRecord fileSharing = this.FileSharing;
			WriteAccessRecord writeAccessRecord = this.WriteAccess;
			WriteProtectRecord writeProtectRecord = this.WriteProtect;
			fileSharing.IsReadOnly = 1;
			fileSharing.Password = FileSharingRecord.HashPassword(password);
			fileSharing.Username = username;
			writeAccessRecord.Username = username;
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x00036E03 File Offset: 0x00035003
		public void UnwriteProtectWorkbook()
		{
			this.records.Remove(this.fileShare);
			this.records.Remove(this.WriteProtect);
			this.fileShare = null;
			this.writeProtect = null;
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x00036E35 File Offset: 0x00035035
		public string ResolveNameXText(int reFindex, int definedNameIndex)
		{
			return this.linkTable.ResolveNameXText(reFindex, definedNameIndex);
		}

		// Token: 0x04000900 RID: 2304
		private const int MAX_SENSITIVE_SHEET_NAME_LEN = 31;

		// Token: 0x04000901 RID: 2305
		private static short CODEPAGE = 1200;

		// Token: 0x04000902 RID: 2306
		protected WorkbookRecordList records = new WorkbookRecordList();

		// Token: 0x04000903 RID: 2307
		protected SSTRecord sst;

		// Token: 0x04000904 RID: 2308
		private LinkTable linkTable;

		// Token: 0x04000905 RID: 2309
		protected List<BoundSheetRecord> boundsheets = new List<BoundSheetRecord>();

		// Token: 0x04000906 RID: 2310
		protected List<FormatRecord> formats = new List<FormatRecord>();

		// Token: 0x04000907 RID: 2311
		protected List<HyperlinkRecord> hyperlinks = new List<HyperlinkRecord>();

		// Token: 0x04000908 RID: 2312
		protected int numxfs;

		// Token: 0x04000909 RID: 2313
		protected int numfonts;

		// Token: 0x0400090A RID: 2314
		private short maxformatid = -1;

		// Token: 0x0400090B RID: 2315
		private bool uses1904datewindowing;

		// Token: 0x0400090C RID: 2316
		private DrawingManager2 drawingManager;

		// Token: 0x0400090D RID: 2317
		private IList escherBSERecords = new ArrayList();

		// Token: 0x0400090E RID: 2318
		private WindowOneRecord windowOne;

		// Token: 0x0400090F RID: 2319
		private FileSharingRecord fileShare;

		// Token: 0x04000910 RID: 2320
		private WriteAccessRecord writeAccess;

		// Token: 0x04000911 RID: 2321
		private WriteProtectRecord writeProtect;
	}
}
