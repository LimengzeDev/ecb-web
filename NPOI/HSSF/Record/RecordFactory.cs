using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using NPOI.HSSF.Record.AutoFilter;
using NPOI.HSSF.Record.Chart;
using NPOI.HSSF.Record.PivotTable;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200029D RID: 669
	public class RecordFactory
	{
		// Token: 0x06001923 RID: 6435 RVA: 0x00058740 File Offset: 0x00056940
		static RecordFactory()
		{
			RecordFactory.recordClasses = new Type[]
			{
				typeof(ArrayRecord),
				typeof(AutoFilterInfoRecord),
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
				typeof(ChartRecord),
				typeof(AlRunsRecord),
				typeof(CodepageRecord),
				typeof(ColumnInfoRecord),
				typeof(ContinueRecord),
				typeof(CountryRecord),
				typeof(CRNCountRecord),
				typeof(CRNRecord),
				typeof(DateWindow1904Record),
				typeof(DBCellRecord),
				typeof(DConRefRecord),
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
				typeof(HeaderFooterRecord),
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
				typeof(NameCommentRecord),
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
				typeof(PrintSizeRecord),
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
				typeof(SCLRecord),
				typeof(SelectionRecord),
				typeof(SeriesRecord),
				typeof(SeriesTextRecord),
				typeof(SharedFormulaRecord),
				typeof(SSTRecord),
				typeof(StringRecord),
				typeof(StyleRecord),
				typeof(SupBookRecord),
				typeof(TabIdRecord),
				typeof(TableRecord),
				typeof(TableStylesRecord),
				typeof(TextObjectRecord),
				typeof(TopMarginRecord),
				typeof(UncalcedRecord),
				typeof(UseSelFSRecord),
				typeof(UserSViewBegin),
				typeof(UserSViewEnd),
				typeof(ValueRangeRecord),
				typeof(VCenterRecord),
				typeof(VerticalPageBreakRecord),
				typeof(WindowOneRecord),
				typeof(WindowProtectRecord),
				typeof(WindowTwoRecord),
				typeof(WriteAccessRecord),
				typeof(WriteProtectRecord),
				typeof(WSBoolRecord),
				typeof(SheetExtRecord),
				typeof(AreaFormatRecord),
				typeof(AreaRecord),
				typeof(AttachedLabelRecord),
				typeof(AxcExtRecord),
				typeof(AxisLineRecord),
				typeof(AxisParentRecord),
				typeof(AxisRecord),
				typeof(AxesUsedRecord),
				typeof(BarRecord),
				typeof(BeginRecord),
				typeof(BopPopCustomRecord),
				typeof(BopPopRecord),
				typeof(BRAIRecord),
				typeof(CatLabRecord),
				typeof(CatSerRangeRecord),
				typeof(Chart3DBarShapeRecord),
				typeof(Chart3dRecord),
				typeof(ChartEndObjectRecord),
				typeof(ChartFormatRecord),
				typeof(ChartFRTInfoRecord),
				typeof(ChartStartObjectRecord),
				typeof(CrtLayout12ARecord),
				typeof(CrtLayout12Record),
				typeof(CrtLineRecord),
				typeof(CrtLinkRecord),
				typeof(CrtMlFrtContinueRecord),
				typeof(CrtMlFrtRecord),
				typeof(DataFormatRecord),
				typeof(DataLabExtContentsRecord),
				typeof(DataLabExtRecord),
				typeof(DatRecord),
				typeof(DefaultTextRecord),
				typeof(DropBarRecord),
				typeof(EndBlockRecord),
				typeof(EndRecord),
				typeof(Fbi2Record),
				typeof(FbiRecord),
				typeof(FontXRecord),
				typeof(FrameRecord),
				typeof(FrtFontListRecord),
				typeof(GelFrameRecord),
				typeof(IFmtRecordRecord),
				typeof(LegendExceptionRecord),
				typeof(LegendRecord),
				typeof(LineFormatRecord),
				typeof(MarkerFormatRecord),
				typeof(ObjectLinkRecord),
				typeof(PicFRecord),
				typeof(PieFormatRecord),
				typeof(PieRecord),
				typeof(PlotAreaRecord),
				typeof(PlotGrowthRecord),
				typeof(PosRecord),
				typeof(RadarAreaRecord),
				typeof(RadarRecord),
				typeof(RichTextStreamRecord),
				typeof(ScatterRecord),
				typeof(SerAuxErrBarRecord),
				typeof(SerAuxTrendRecord),
				typeof(SerFmtRecord),
				typeof(SeriesIndexRecord),
				typeof(SeriesListRecord),
				typeof(SerParentRecord),
				typeof(SerToCrtRecord),
				typeof(ShapePropsStreamRecord),
				typeof(ShtPropsRecord),
				typeof(StartBlockRecord),
				typeof(SurfRecord),
				typeof(TextPropsStreamRecord),
				typeof(TextRecord),
				typeof(TickRecord),
				typeof(UnitsRecord),
				typeof(YMultRecord),
				typeof(DataItemRecord),
				typeof(ExtendedPivotTableViewFieldsRecord),
				typeof(PageItemRecord),
				typeof(StreamIDRecord),
				typeof(ViewDefinitionRecord),
				typeof(ViewFieldsRecord),
				typeof(ViewSourceRecord),
				typeof(AutoFilterRecord),
				typeof(FilterModeRecord),
				typeof(Excel9FileRecord)
			};
			RecordFactory._recordCreatorsById = RecordFactory.RecordsToMap(RecordFactory.recordClasses);
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x00059368 File Offset: 0x00057568
		public static Type GetRecordClass(int sid)
		{
			RecordFactory.I_RecordCreator i_RecordCreator = RecordFactory._recordCreatorsById[(short)sid];
			if (i_RecordCreator == null)
			{
				return null;
			}
			return i_RecordCreator.GetRecordClass();
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x0005938D File Offset: 0x0005758D
		public static void SetCapacity(int capacity)
		{
			RecordFactory.NUM_RECORDS = capacity;
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x00059398 File Offset: 0x00057598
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

		// Token: 0x06001927 RID: 6439 RVA: 0x000593CC File Offset: 0x000575CC
		[Obsolete]
		private static void AddAll(List<Record> destList, Record[] srcRecs)
		{
			for (int i = 0; i < srcRecs.Length; i++)
			{
				destList.Add(srcRecs[i]);
			}
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x000593F0 File Offset: 0x000575F0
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

		// Token: 0x06001929 RID: 6441 RVA: 0x00059454 File Offset: 0x00057654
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

		// Token: 0x0600192A RID: 6442 RVA: 0x000594B0 File Offset: 0x000576B0
		public static Record CreateSingleRecord(RecordInputStream in1)
		{
			if (RecordFactory._recordCreatorsById.ContainsKey(in1.Sid))
			{
				RecordFactory.I_RecordCreator i_RecordCreator = RecordFactory._recordCreatorsById[in1.Sid];
				return i_RecordCreator.Create(in1);
			}
			return new UnknownRecord(in1);
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x000594F0 File Offset: 0x000576F0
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

		// Token: 0x0600192C RID: 6444 RVA: 0x00059534 File Offset: 0x00057734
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

		// Token: 0x0600192D RID: 6445 RVA: 0x000595A0 File Offset: 0x000577A0
		public static short[] GetAllKnownRecordSIDs()
		{
			if (RecordFactory._allKnownRecordSIDs == null)
			{
				short[] array = new short[RecordFactory._recordCreatorsById.Count];
				int num = 0;
				foreach (KeyValuePair<short, RecordFactory.I_RecordCreator> keyValuePair in RecordFactory._recordCreatorsById)
				{
					array[num++] = keyValuePair.Key;
				}
				Array.Sort<short>(array);
				RecordFactory._allKnownRecordSIDs = array;
			}
			return (short[])RecordFactory._allKnownRecordSIDs.Clone();
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x00059630 File Offset: 0x00057830
		private static Dictionary<short, RecordFactory.I_RecordCreator> RecordsToMap(Type[] records)
		{
			Dictionary<short, RecordFactory.I_RecordCreator> dictionary = new Dictionary<short, RecordFactory.I_RecordCreator>();
			Hashtable hashtable = new Hashtable(records.Length * 3 / 2);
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
				if (hashtable.Contains(type))
				{
					throw new Exception("duplicate record class (" + type.Name + ")");
				}
				hashtable.Add(type, type);
				short key = 0;
				try
				{
					key = (short)type.GetField("sid").GetValue(null);
				}
				catch (Exception ex)
				{
					throw new RecordFormatException("Unable to determine record types", ex);
				}
				if (dictionary.ContainsKey(key))
				{
					Type recordClass = dictionary[key].GetRecordClass();
					throw new RuntimeException(string.Concat(new string[]
					{
						"duplicate record sid 0x",
						key.ToString("X", CultureInfo.CurrentCulture),
						" for classes (",
						type.Name,
						") and (",
						recordClass.Name,
						")"
					}));
				}
				dictionary[key] = RecordFactory.GetRecordCreator(type);
			}
			return dictionary;
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x000597AC File Offset: 0x000579AC
		[Obsolete]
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

		// Token: 0x06001930 RID: 6448 RVA: 0x00059824 File Offset: 0x00057A24
		private static RecordFactory.I_RecordCreator GetRecordCreator(Type recClass)
		{
			try
			{
				ConstructorInfo constructor = recClass.GetConstructor(RecordFactory.CONSTRUCTOR_ARGS);
				if (constructor != null)
				{
					return new RecordFactory.ReflectionConstructorRecordCreator(constructor);
				}
			}
			catch (Exception)
			{
			}
			RecordFactory.I_RecordCreator result;
			try
			{
				MethodInfo method = recClass.GetMethod("Create", RecordFactory.CONSTRUCTOR_ARGS);
				result = new RecordFactory.ReflectionMethodRecordCreator(method);
			}
			catch (Exception)
			{
				throw new RuntimeException("Failed to find constructor or create method for (" + recClass.Name + ").");
			}
			return result;
		}

		// Token: 0x04000EAA RID: 3754
		private static int NUM_RECORDS = 512;

		// Token: 0x04000EAB RID: 3755
		private static Type[] recordClasses;

		// Token: 0x04000EAC RID: 3756
		private static Type[] CONSTRUCTOR_ARGS = new Type[]
		{
			typeof(RecordInputStream)
		};

		// Token: 0x04000EAD RID: 3757
		private static Dictionary<short, RecordFactory.I_RecordCreator> _recordCreatorsById = null;

		// Token: 0x04000EAE RID: 3758
		private static short[] _allKnownRecordSIDs;

		// Token: 0x0200029E RID: 670
		private interface I_RecordCreator
		{
			// Token: 0x06001932 RID: 6450
			Record Create(RecordInputStream in1);

			// Token: 0x06001933 RID: 6451
			Type GetRecordClass();
		}

		// Token: 0x0200029F RID: 671
		private class ReflectionConstructorRecordCreator : RecordFactory.I_RecordCreator
		{
			// Token: 0x06001934 RID: 6452 RVA: 0x000598B0 File Offset: 0x00057AB0
			public ReflectionConstructorRecordCreator(ConstructorInfo c)
			{
				this._c = c;
			}

			// Token: 0x06001935 RID: 6453 RVA: 0x000598C0 File Offset: 0x00057AC0
			public Record Create(RecordInputStream in1)
			{
				object[] parameters = new object[]
				{
					in1
				};
				Record result;
				try
				{
					result = (Record)this._c.Invoke(parameters);
				}
				catch (Exception ex)
				{
					throw new RecordFormatException("Unable to construct record instance", ex.InnerException);
				}
				return result;
			}

			// Token: 0x06001936 RID: 6454 RVA: 0x00059914 File Offset: 0x00057B14
			public Type GetRecordClass()
			{
				return this._c.DeclaringType;
			}

			// Token: 0x04000EAF RID: 3759
			private ConstructorInfo _c;
		}

		// Token: 0x020002A0 RID: 672
		private class ReflectionMethodRecordCreator : RecordFactory.I_RecordCreator
		{
			// Token: 0x06001937 RID: 6455 RVA: 0x00059921 File Offset: 0x00057B21
			public ReflectionMethodRecordCreator(MethodInfo m)
			{
				this._m = m;
			}

			// Token: 0x06001938 RID: 6456 RVA: 0x00059930 File Offset: 0x00057B30
			public Record Create(RecordInputStream in1)
			{
				object[] parameters = new object[]
				{
					in1
				};
				Record result;
				try
				{
					result = (Record)this._m.Invoke(null, parameters);
				}
				catch (Exception ex)
				{
					throw new RecordFormatException("Unable to construct record instance", ex.InnerException);
				}
				return result;
			}

			// Token: 0x06001939 RID: 6457 RVA: 0x00059984 File Offset: 0x00057B84
			public Type GetRecordClass()
			{
				return this._m.DeclaringType;
			}

			// Token: 0x04000EB0 RID: 3760
			private MethodInfo _m;
		}
	}
}
