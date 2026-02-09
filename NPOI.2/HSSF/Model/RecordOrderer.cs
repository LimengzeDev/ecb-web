using System;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000277 RID: 631
	public class RecordOrderer
	{
		// Token: 0x060016D3 RID: 5843 RVA: 0x0003DB74 File Offset: 0x0003BD74
		private RecordOrderer()
		{
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x0003DB7C File Offset: 0x0003BD7C
		public static void AddNewSheetRecord(List<RecordBase> sheetRecords, RecordBase newRecord)
		{
			int index = RecordOrderer.FindSheetInsertPos(sheetRecords, newRecord.GetType());
			sheetRecords.Insert(index, newRecord);
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x0003DBA0 File Offset: 0x0003BDA0
		private static int FindSheetInsertPos(List<RecordBase> records, Type recClass)
		{
			if (recClass == typeof(DataValidityTable))
			{
				return RecordOrderer.FindDataValidationTableInsertPos(records);
			}
			if (recClass == typeof(MergedCellsTable))
			{
				return RecordOrderer.FindInsertPosForNewMergedRecordTable(records);
			}
			if (recClass == typeof(ConditionalFormattingTable))
			{
				return RecordOrderer.FindInsertPosForNewCondFormatTable(records);
			}
			if (recClass == typeof(GutsRecord))
			{
				return RecordOrderer.GetGutsRecordInsertPos(records);
			}
			if (recClass == typeof(PageSettingsBlock))
			{
				return RecordOrderer.GetPageBreakRecordInsertPos(records);
			}
			if (recClass == typeof(WorksheetProtectionBlock))
			{
				return RecordOrderer.GetWorksheetProtectionBlockInsertPos(records);
			}
			throw new InvalidOperationException("Unexpected record class (" + recClass.Name + ")");
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x0003DC40 File Offset: 0x0003BE40
		private static int GetWorksheetProtectionBlockInsertPos(List<RecordBase> records)
		{
			int i = RecordOrderer.GetDimensionsIndex(records);
			while (i > 0)
			{
				i--;
				object rb = records[i];
				if (!RecordOrderer.IsProtectionSubsequentRecord(rb))
				{
					return i + 1;
				}
			}
			throw new InvalidOperationException("did not find insert pos for protection block");
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x0003DC7C File Offset: 0x0003BE7C
		private static bool IsProtectionSubsequentRecord(object rb)
		{
			if (rb is ColumnInfoRecordsAggregate)
			{
				return true;
			}
			if (rb is Record)
			{
				Record record = (Record)rb;
				short sid = record.Sid;
				if (sid == 85 || sid == 144)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x0003DCBC File Offset: 0x0003BEBC
		private static int GetPageBreakRecordInsertPos(List<RecordBase> records)
		{
			int dimensionsIndex = RecordOrderer.GetDimensionsIndex(records);
			int i = dimensionsIndex - 1;
			while (i > 0)
			{
				i--;
				RecordBase rb = records[i];
				if (RecordOrderer.IsPageBreakPriorRecord(rb))
				{
					return i + 1;
				}
			}
			throw new InvalidOperationException("Did not Find insert point for GUTS");
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x0003DCFC File Offset: 0x0003BEFC
		private static bool IsPageBreakPriorRecord(RecordBase rb)
		{
			if (rb is Record)
			{
				Record record = (Record)rb;
				short sid = record.Sid;
				if (sid <= 95)
				{
					if (sid <= 34)
					{
						switch (sid)
						{
						case 12:
						case 13:
						case 14:
						case 15:
						case 16:
						case 17:
							break;
						default:
							if (sid != 34)
							{
								return false;
							}
							break;
						}
					}
					else
					{
						switch (sid)
						{
						case 42:
						case 43:
							break;
						default:
							switch (sid)
							{
							case 94:
							case 95:
								break;
							default:
								return false;
							}
							break;
						}
					}
				}
				else if (sid <= 523)
				{
					switch (sid)
					{
					case 129:
					case 130:
						break;
					default:
						if (sid != 523)
						{
							return false;
						}
						break;
					}
				}
				else if (sid != 549 && sid != 2057)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x0003DDB4 File Offset: 0x0003BFB4
		private static int FindInsertPosForNewCondFormatTable(List<RecordBase> records)
		{
			int i = records.Count - 2;
			while (i >= 0)
			{
				object obj = records[i];
				if (obj is MergedCellsTable)
				{
					return i + 1;
				}
				Record record = (Record)obj;
				short sid = record.Sid;
				if (sid <= 153)
				{
					if (sid == 29 || sid == 65 || sid == 153)
					{
						goto IL_73;
					}
				}
				else if (sid <= 239)
				{
					if (sid == 160 || sid == 239)
					{
						goto IL_73;
					}
				}
				else if (sid == 351 || sid == 574)
				{
					goto IL_73;
				}
				i--;
				continue;
				IL_73:
				return i + 1;
			}
			throw new InvalidOperationException("Did not Find Window2 record");
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0003DE4C File Offset: 0x0003C04C
		private static int FindInsertPosForNewMergedRecordTable(List<RecordBase> records)
		{
			for (int i = records.Count - 2; i >= 0; i--)
			{
				object obj = records[i];
				if (obj is Record)
				{
					Record record = (Record)obj;
					short sid = record.Sid;
					if (sid <= 65)
					{
						if (sid != 29 && sid != 65)
						{
							goto IL_56;
						}
					}
					else if (sid != 153 && sid != 160 && sid != 574)
					{
						goto IL_56;
					}
					return i + 1;
				}
				IL_56:;
			}
			throw new InvalidOperationException("Did not Find Window2 record");
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x0003DEC4 File Offset: 0x0003C0C4
		private static int FindDataValidationTableInsertPos(List<RecordBase> records)
		{
			int i = records.Count - 1;
			if (!(records[i] is EOFRecord))
			{
				throw new InvalidOperationException("Last sheet record should be EOFRecord");
			}
			while (i > 0)
			{
				i--;
				RecordBase recordBase = records[i];
				if (RecordOrderer.IsDVTPriorRecord(recordBase))
				{
					Record record = (Record)records[i + 1];
					if (!RecordOrderer.IsDVTSubsequentRecord(record.Sid))
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Unexpected (",
							record.GetType().Name,
							") found after (",
							recordBase.GetType().Name,
							")"
						}));
					}
					return i + 1;
				}
				else
				{
					Record record2 = (Record)recordBase;
					if (!RecordOrderer.IsDVTSubsequentRecord(record2.Sid))
					{
						throw new InvalidOperationException("Unexpected (" + record2.GetType().Name + ") while looking for DV Table insert pos");
					}
				}
			}
			return 0;
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x0003DFB4 File Offset: 0x0003C1B4
		private static bool IsDVTPriorRecord(RecordBase rb)
		{
			if (rb is MergedCellsTable || rb is ConditionalFormattingTable)
			{
				return true;
			}
			short sid = ((Record)rb).Sid;
			short num = sid;
			if (num <= 160)
			{
				if (num <= 65)
				{
					if (num != 29 && num != 65)
					{
						return false;
					}
				}
				else if (num != 153 && num != 160)
				{
					return false;
				}
			}
			else if (num <= 351)
			{
				if (num != 239 && num != 351)
				{
					return false;
				}
			}
			else if (num != 440 && num != 574 && num != 2048)
			{
				return false;
			}
			return true;
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x0003E044 File Offset: 0x0003C244
		private static bool IsDVTSubsequentRecord(short sid)
		{
			if (sid != 10 && sid != 2146)
			{
				switch (sid)
				{
				case 2151:
				case 2152:
					break;
				default:
					return false;
				}
			}
			return true;
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x0003E07C File Offset: 0x0003C27C
		private static int GetDimensionsIndex(List<RecordBase> records)
		{
			int count = records.Count;
			for (int i = 0; i < count; i++)
			{
				if (records[i] is DimensionsRecord)
				{
					return i;
				}
			}
			throw new InvalidOperationException("DimensionsRecord not found");
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x0003E0B8 File Offset: 0x0003C2B8
		private static int GetGutsRecordInsertPos(List<RecordBase> records)
		{
			int dimensionsIndex = RecordOrderer.GetDimensionsIndex(records);
			int i = dimensionsIndex - 1;
			while (i > 0)
			{
				i--;
				RecordBase rb = records[i];
				if (RecordOrderer.IsGutsPriorRecord(rb))
				{
					return i + 1;
				}
			}
			throw new InvalidOperationException("Did not Find insert point for GUTS");
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x0003E0F8 File Offset: 0x0003C2F8
		private static bool IsGutsPriorRecord(RecordBase rb)
		{
			if (rb is Record)
			{
				Record record = (Record)rb;
				short sid = record.Sid;
				if (sid <= 43)
				{
					switch (sid)
					{
					case 12:
					case 13:
					case 14:
					case 15:
					case 16:
					case 17:
						break;
					default:
						if (sid != 34)
						{
							switch (sid)
							{
							case 42:
							case 43:
								break;
							default:
								return false;
							}
						}
						break;
					}
				}
				else if (sid <= 130)
				{
					switch (sid)
					{
					case 94:
					case 95:
						break;
					default:
						if (sid != 130)
						{
							return false;
						}
						break;
					}
				}
				else if (sid != 523 && sid != 2057)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x0003E194 File Offset: 0x0003C394
		public static bool IsEndOfRowBlock(int sid)
		{
			if (sid <= 176)
			{
				if (sid <= 61)
				{
					if (sid == 10)
					{
						throw new InvalidOperationException("Found EOFRecord before WindowTwoRecord was encountered");
					}
					if (sid != 61)
					{
						goto IL_6F;
					}
				}
				else if (sid != 93 && sid != 176)
				{
					goto IL_6F;
				}
			}
			else if (sid <= 434)
			{
				switch (sid)
				{
				case 236:
				case 237:
					break;
				default:
					if (sid != 434)
					{
						goto IL_6F;
					}
					return true;
				}
			}
			else if (sid != 438 && sid != 574)
			{
				goto IL_6F;
			}
			return true;
			IL_6F:
			return PageSettingsBlock.IsComponentRecord(sid);
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x0003E218 File Offset: 0x0003C418
		public static bool IsRowBlockRecord(int sid)
		{
			if (sid <= 520)
			{
				if (sid != 6 && sid != 253)
				{
					switch (sid)
					{
					case 513:
					case 515:
					case 516:
					case 517:
					case 520:
						break;
					case 514:
					case 518:
					case 519:
						return false;
					default:
						return false;
					}
				}
			}
			else if (sid <= 566)
			{
				if (sid != 545 && sid != 566)
				{
					return false;
				}
			}
			else if (sid != 638 && sid != 1212)
			{
				return false;
			}
			return true;
		}
	}
}
