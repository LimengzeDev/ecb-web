using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NPOI.HSSF.Record.AutoFilter;
using NPOI.HSSF.Record.Chart;
using NPOI.HSSF.Record.PivotTable;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003C0 RID: 960
	public class RecordFactory
	{
		// Token: 0x060022EB RID: 8939 RVA: 0x0006722B File Offset: 0x0006542B
		public static void SetCapacity(int capacity)
		{
			RecordFactory.NUM_RECORDS = capacity;
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x00067234 File Offset: 0x00065434
		public static List<Record> CreateRecords(Stream in1)
		{
			List<Record> list = new List<Record>(RecordFactory.NUM_RECORDS);
			RecordFactoryInputStream recordFactoryInputStream = new RecordFactoryInputStream(in1, true);
			Record item;
			while ((item = recordFactoryInputStream.NextRecord()) != null)
			{
				list.Add(item);
			}
			return list;
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x00067268 File Offset: 0x00065468
		private static void AddAll(List<Record> destList, Record[] srcRecs)
		{
			for (int i = 0; i < srcRecs.Length; i++)
			{
				destList.Add(srcRecs[i]);
			}
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x0006728C File Offset: 0x0006548C
		public static Record[] CreateRecord(RecordInputStream in1)
		{
			Record record = RecordFactory.CreateSingleRecord(in1);
			if (record is DBCellRecord)
			{
				return new Record[1];
			}
			if (record is RKRecord)
			{
				return new Record[]
				{
					RecordFactory.ConvertToNumberRecord((RKRecord)record)
				};
			}
			if (record is MulRKRecord)
			{
				return RecordFactory.ConvertRKRecords((MulRKRecord)record);
			}
			return new Record[]
			{
				record
			};
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x000672F0 File Offset: 0x000654F0
		public static BlankRecord[] ConvertBlankRecords(MulBlankRecord mbk)
		{
			BlankRecord[] array = new BlankRecord[mbk.NumColumns];
			for (int i = 0; i < mbk.NumColumns; i++)
			{
				array[i] = new BlankRecord
				{
					Column = i + mbk.FirstColumn,
					Row = mbk.Row,
					XFIndex = mbk.GetXFAt(i)
				};
			}
			return array;
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x0006734C File Offset: 0x0006554C
		public static Record CreateSingleRecord(RecordInputStream in1)
		{
			ConstructorInfo constructorInfo = (ConstructorInfo)RecordFactory.recordsMap[in1.Sid];
			if (constructorInfo == null)
			{
				return new UnknownRecord(in1);
			}
			Record result;
			try
			{
				result = (Record)constructorInfo.Invoke(new object[]
				{
					in1
				});
			}
			catch (TargetInvocationException ex)
			{
				throw new RecordFormatException("Unable to construct record instance: " + in1.Sid, ex.InnerException);
			}
			catch (ArgumentException)
			{
				throw;
			}
			catch (MethodAccessException)
			{
				throw;
			}
			return result;
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x000673EC File Offset: 0x000655EC
		public static NumberRecord ConvertToNumberRecord(RKRecord rk)
		{
			return new NumberRecord
			{
				Column = rk.Column,
				Row = rk.Row,
				XFIndex = rk.XFIndex,
				Value = rk.RKNumber
			};
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x00067430 File Offset: 0x00065630
		public static NumberRecord[] ConvertRKRecords(MulRKRecord mrk)
		{
			NumberRecord[] array = new NumberRecord[mrk.NumColumns];
			for (int i = 0; i < mrk.NumColumns; i++)
			{
				array[i] = new NumberRecord
				{
					Column = (int)((short)(i + (int)mrk.FirstColumn)),
					Row = mrk.Row,
					XFIndex = mrk.GetXFAt(i),
					Value = mrk.GetRKNumberAt(i)
				};
			}
			return array;
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x0006749C File Offset: 0x0006569C
		public static short[] GetAllKnownRecordSIDs()
		{
			short[] array = new short[RecordFactory.recordsMap.Count];
			int num = 0;
			foreach (object obj in RecordFactory.recordsMap.Keys)
			{
				short value = (short)obj;
				array[num++] = Convert.ToInt16(value);
			}
			return array;
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x000674F0 File Offset: 0x000656F0
		private static Hashtable RecordsToMap(Type[] records)
		{
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable(records.Length * 3 / 2);
			foreach (Type type in records)
			{
				if (!typeof(Record).IsAssignableFrom(type))
				{
					throw new Exception("Invalid record sub-class (" + type.Name + ")");
				}
				if (type.IsAbstract)
				{
					throw new Exception("Invalid record class (" + type.Name + ") - must not be abstract");
				}
				if (hashtable2.Contains(type))
				{
					throw new Exception("duplicate record class (" + type.Name + ")");
				}
				hashtable2.Add(type, type);
				short num;
				ConstructorInfo constructor;
				try
				{
					num = (short)type.GetField("sid").GetValue(null);
					constructor = type.GetConstructor(new Type[]
					{
						typeof(RecordInputStream)
					});
				}
				catch (Exception thr)
				{
					throw new RecordFormatException("Unable to determine record types", thr);
				}
				hashtable[num] = constructor;
			}
			return hashtable;
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x00067618 File Offset: 0x00065818
		private static void CheckZeros(Stream in1, int avail)
		{
			int num = 0;
			for (;;)
			{
				int num2 = in1.ReadByte();
				if (num2 < 0)
				{
					break;
				}
				if (num2 != 0)
				{
					Console.Error.WriteLine(HexDump.ByteToHex(num2));
				}
				num++;
			}
			if (avail != num)
			{
				Console.Error.WriteLine(string.Concat(new object[]
				{
					"avail!=count (",
					avail,
					"!=",
					num,
					")."
				}));
			}
		}

		// Token: 0x04001076 RID: 4214
		private static int NUM_RECORDS = 10000;

		// Token: 0x04001077 RID: 4215
		private static Type[] records = new Type[]
		{
			typeof(ArrayRecord),
			typeof(BackupRecord),
			typeof(BlankRecord),
			typeof(BOFRecord),
			typeof(BookBoolRecord),
			typeof(BoolErrRecord),
			typeof(BottomMarginRecord),
			typeof(BoundSheetRecord),
			typeof(CalcCountRecord),
			typeof(CalcModeRecord),
			typeof(CFHeaderRecord),
			typeof(CFRuleRecord),
			typeof(CodepageRecord),
			typeof(ColumnInfoRecord),
			typeof(ContinueRecord),
			typeof(CountryRecord),
			typeof(CRNCountRecord),
			typeof(CRNRecord),
			typeof(DateWindow1904Record),
			typeof(DBCellRecord),
			typeof(DefaultColWidthRecord),
			typeof(DefaultRowHeightRecord),
			typeof(DeltaRecord),
			typeof(DimensionsRecord),
			typeof(DrawingGroupRecord),
			typeof(DrawingRecord),
			typeof(DrawingSelectionRecord),
			typeof(DSFRecord),
			typeof(DVALRecord),
			typeof(DVRecord),
			typeof(EOFRecord),
			typeof(ExtendedFormatRecord),
			typeof(ExternalNameRecord),
			typeof(ExternSheetRecord),
			typeof(ExtSSTRecord),
			typeof(FilePassRecord),
			typeof(FileSharingRecord),
			typeof(FnGroupCountRecord),
			typeof(FontRecord),
			typeof(FooterRecord),
			typeof(FormatRecord),
			typeof(FormulaRecord),
			typeof(GridsetRecord),
			typeof(GutsRecord),
			typeof(HCenterRecord),
			typeof(HeaderRecord),
			typeof(HideObjRecord),
			typeof(HorizontalPageBreakRecord),
			typeof(HyperlinkRecord),
			typeof(IndexRecord),
			typeof(InterfaceEndRecord),
			typeof(InterfaceHdrRecord),
			typeof(IterationRecord),
			typeof(LabelRecord),
			typeof(LabelSSTRecord),
			typeof(LeftMarginRecord),
			typeof(MergeCellsRecord),
			typeof(MMSRecord),
			typeof(MulBlankRecord),
			typeof(MulRKRecord),
			typeof(NameRecord),
			typeof(NoteRecord),
			typeof(NumberRecord),
			typeof(ObjectProtectRecord),
			typeof(ObjRecord),
			typeof(PaletteRecord),
			typeof(PaneRecord),
			typeof(PasswordRecord),
			typeof(PasswordRev4Record),
			typeof(PrecisionRecord),
			typeof(PrintGridlinesRecord),
			typeof(PrintHeadersRecord),
			typeof(PrintSetupRecord),
			typeof(ProtectionRev4Record),
			typeof(ProtectRecord),
			typeof(RecalcIdRecord),
			typeof(RefModeRecord),
			typeof(RefreshAllRecord),
			typeof(RightMarginRecord),
			typeof(RKRecord),
			typeof(RowRecord),
			typeof(SaveRecalcRecord),
			typeof(ScenarioProtectRecord),
			typeof(SelectionRecord),
			typeof(SharedFormulaRecord),
			typeof(SSTRecord),
			typeof(StringRecord),
			typeof(StyleRecord),
			typeof(SupBookRecord),
			typeof(TabIdRecord),
			typeof(TableRecord),
			typeof(TextObjectRecord),
			typeof(TopMarginRecord),
			typeof(UncalcedRecord),
			typeof(UseSelFSRecord),
			typeof(VCenterRecord),
			typeof(VerticalPageBreakRecord),
			typeof(WindowOneRecord),
			typeof(WindowProtectRecord),
			typeof(WindowTwoRecord),
			typeof(WriteAccessRecord),
			typeof(WriteProtectRecord),
			typeof(WSBoolRecord),
			typeof(SheetExtRecord),
			typeof(BeginRecord),
			typeof(ChartFRTInfoRecord),
			typeof(ChartStartBlockRecord),
			typeof(ChartEndBlockRecord),
			typeof(ChartStartObjectRecord),
			typeof(ChartEndObjectRecord),
			typeof(ChartRecord),
			typeof(ChartTitleFormatRecord),
			typeof(ChartFormatRecord),
			typeof(CatLabRecord),
			typeof(EndRecord),
			typeof(PrintSizeRecord),
			typeof(TableStylesRecord),
			typeof(AreaFormatRecord),
			typeof(AreaRecord),
			typeof(AxisLineFormatRecord),
			typeof(AxisOptionsRecord),
			typeof(AxisParentRecord),
			typeof(AxisRecord),
			typeof(Chart3DBarShapeRecord),
			typeof(CrtLinkRecord),
			typeof(AxisUsedRecord),
			typeof(BarRecord),
			typeof(CategorySeriesAxisRecord),
			typeof(DataFormatRecord),
			typeof(DataLabelExtensionRecord),
			typeof(DefaultDataLabelTextPropertiesRecord),
			typeof(FrameRecord),
			typeof(LegendRecord),
			typeof(FontBasisRecord),
			typeof(FontIndexRecord),
			typeof(LineFormatRecord),
			typeof(LinkedDataRecord),
			typeof(NumberFormatIndexRecord),
			typeof(ObjectLinkRecord),
			typeof(PlotAreaRecord),
			typeof(PlotGrowthRecord),
			typeof(PosRecord),
			typeof(SCLRecord),
			typeof(SeriesRecord),
			typeof(SeriesChartGroupIndexRecord),
			typeof(SeriesLabelsRecord),
			typeof(SeriesListRecord),
			typeof(SeriesTextRecord),
			typeof(SeriesToChartGroupRecord),
			typeof(SheetPropertiesRecord),
			typeof(TextRecord),
			typeof(TickRecord),
			typeof(UnitsRecord),
			typeof(ValueRangeRecord),
			typeof(DataItemRecord),
			typeof(ExtendedPivotTableViewFieldsRecord),
			typeof(PageItemRecord),
			typeof(StreamIDRecord),
			typeof(ViewDefinitionRecord),
			typeof(ViewFieldsRecord),
			typeof(ViewSourceRecord),
			typeof(AutoFilterInfoRecord),
			typeof(AutoFilterRecord),
			typeof(FilterModeRecord),
			typeof(Excel9FileRecord)
		};

		// Token: 0x04001078 RID: 4216
		private static Hashtable recordsMap = RecordFactory.RecordsToMap(RecordFactory.records);
	}
}
