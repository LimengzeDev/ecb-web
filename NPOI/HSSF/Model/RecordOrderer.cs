using System;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;

namespace NPOI.HSSF.Model
{
	// Token: 0x0200018E RID: 398
	public class RecordOrderer
	{
		// Token: 0x06000BF9 RID: 3065 RVA: 0x0002E5E3 File Offset: 0x0002C7E3
		private RecordOrderer()
		{
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0002E5EC File Offset: 0x0002C7EC
		public static void AddNewSheetRecord(List<RecordBase> sheetRecords, RecordBase newRecord)
		{
			int index = RecordOrderer.FindSheetInsertPos(sheetRecords, newRecord.GetType());
			sheetRecords.Insert(index, newRecord);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0002E610 File Offset: 0x0002C810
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

		// Token: 0x06000BFC RID: 3068 RVA: 0x0002E6D0 File Offset: 0x0002C8D0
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

		// Token: 0x06000BFD RID: 3069 RVA: 0x0002E70C File Offset: 0x0002C90C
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

		// Token: 0x06000BFE RID: 3070 RVA: 0x0002E74C File Offset: 0x0002C94C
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

		// Token: 0x06000BFF RID: 3071 RVA: 0x0002E78C File Offset: 0x0002C98C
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

		// Token: 0x06000C00 RID: 3072 RVA: 0x0002E844 File Offset: 0x0002CA44
		private static int FindInsertPosForNewCondFormatTable(List<RecordBase> records)
		{
			for (int i = records.Count - 2; i >= 0; i--)
			{
				object obj = records[i];
				if (obj is MergedCellsTable)
				{
					return i + 1;
				}
				if (!(obj is DataValidityTable))
				{
					Record record = (Record)obj;
					short sid = record.Sid;
					if (sid <= 153)
					{
						if (sid != 29 && sid != 65 && sid != 153)
						{
							goto IL_7F;
						}
					}
					else if (sid <= 239)
					{
						if (sid != 160 && sid != 239)
						{
							goto IL_7F;
						}
					}
					else if (sid != 351 && sid != 574)
					{
						goto IL_7F;
					}
					return i + 1;
				}
				IL_7F:;
			}
			throw new InvalidOperationException("Did not Find Window2 record");
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0002E8E4 File Offset: 0x0002CAE4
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

		// Token: 0x06000C02 RID: 3074 RVA: 0x0002E95C File Offset: 0x0002CB5C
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

		// Token: 0x06000C03 RID: 3075 RVA: 0x0002EA4C File Offset: 0x0002CC4C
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

		// Token: 0x06000C04 RID: 3076 RVA: 0x0002EADC File Offset: 0x0002CCDC
		private static bool IsDVTSubsequentRecord(short sid)
		{
			if (sid <= 2146)
			{
				if (sid != 10 && sid != 2146)
				{
					return false;
				}
			}
			else
			{
				switch (sid)
				{
				case 2151:
				case 2152:
					break;
				default:
					if (sid != 2248)
					{
						return false;
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0002EB24 File Offset: 0x0002CD24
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

		// Token: 0x06000C06 RID: 3078 RVA: 0x0002EB60 File Offset: 0x0002CD60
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

		// Token: 0x06000C07 RID: 3079 RVA: 0x0002EBA0 File Offset: 0x0002CDA0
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

		// Token: 0x06000C08 RID: 3080 RVA: 0x0002EC3C File Offset: 0x0002CE3C
		public static bool IsEndOfRowBlock(int sid)
		{
			if (sid <= 128)
			{
				if (sid <= 61)
				{
					if (sid == 10)
					{
						throw new InvalidOperationException("Found EOFRecord before WindowTwoRecord was encountered");
					}
					if (sid != 61)
					{
						goto IL_7C;
					}
				}
				else if (sid != 93 && sid != 125 && sid != 128)
				{
					goto IL_7C;
				}
			}
			else if (sid <= 237)
			{
				if (sid != 176)
				{
					switch (sid)
					{
					case 236:
					case 237:
						break;
					default:
						goto IL_7C;
					}
				}
			}
			else
			{
				if (sid == 434)
				{
					return true;
				}
				if (sid != 438 && sid != 574)
				{
					goto IL_7C;
				}
			}
			return true;
			IL_7C:
			return PageSettingsBlock.IsComponentRecord(sid);
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0002ECCC File Offset: 0x0002CECC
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
