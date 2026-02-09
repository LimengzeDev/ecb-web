using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace COM.Excel
{
	// Token: 0x02000002 RID: 2
	public class cExcelFile
	{
		// Token: 0x06000001 RID: 1
		[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory", ExactSpelling = true, SetLastError = true)]
		private static extern void CopyMemory([MarshalAs(UnmanagedType.AnsiBStr)] ref string lpvDest, ref short lpvSource, int cbCopy);

		// Token: 0x17000001 RID: 1
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000450
		public bool PrintGridLines
		{
			set
			{
				try
				{
					cExcelFile.PRINT_GRIDLINES_RECORD print_GRIDLINES_RECORD;
					print_GRIDLINES_RECORD.opcode = 43;
					print_GRIDLINES_RECORD.length = 2;
					if (value)
					{
						print_GRIDLINES_RECORD.PrintFlag = 1;
					}
					else
					{
						print_GRIDLINES_RECORD.PrintFlag = 0;
					}
					FileSystem.FilePut((int)this.m_shtFileNumber, print_GRIDLINES_RECORD, -1L);
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x17000002 RID: 2
		// (set) Token: 0x06000003 RID: 3 RVA: 0x000020C8 File Offset: 0x000004C8
		public bool ProtectSpreadsheet
		{
			set
			{
				try
				{
					cExcelFile.PROTECT_SPREADSHEET_RECORD protect_SPREADSHEET_RECORD;
					protect_SPREADSHEET_RECORD.opcode = 18;
					protect_SPREADSHEET_RECORD.length = 2;
					if (value)
					{
						protect_SPREADSHEET_RECORD.Protect = 1;
					}
					else
					{
						protect_SPREADSHEET_RECORD.Protect = 0;
					}
					FileSystem.FilePut((int)this.m_shtFileNumber, protect_SPREADSHEET_RECORD, -1L);
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002140 File Offset: 0x00000540
		public int CreateFile(string strFileName)
		{
			try
			{
				if (File.Exists(strFileName))
				{
					File.SetAttributes(strFileName, FileAttributes.Normal);
					File.Delete(strFileName);
				}
				this.m_shtFileNumber = checked((short)FileSystem.FreeFile());
				FileSystem.FileOpen((int)this.m_shtFileNumber, strFileName, OpenMode.Binary, OpenAccess.Default, OpenShare.Default, -1);
				FileSystem.FilePut((int)this.m_shtFileNumber, this.m_udtBEG_FILE_MARKER, -1L);
				this.WriteDefaultFormats();
				this.m_shtHorizPageBreakRows = new short[1];
				this.m_shtNumHorizPageBreaks = 0;
			}
			catch (Exception ex)
			{
				int number = Information.Err().Number;
			}
			int result;
			return result;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021F4 File Offset: 0x000005F4
		public int CloseFile()
		{
			int result;
			try
			{
				if (this.m_shtFileNumber > 0)
				{
					if (this.m_shtNumHorizPageBreaks > 0)
					{
						int num = Information.UBound(this.m_shtHorizPageBreakRows, 1);
						int num2 = Information.LBound(this.m_shtHorizPageBreakRows, 1);
						short num6;
						short num7;
						checked
						{
							for (int i = num; i >= num2; i += -1)
							{
								int num3 = Information.LBound(this.m_shtHorizPageBreakRows, 1) + 1;
								int num4 = i;
								for (int j = num3; j <= num4; j++)
								{
									if (this.m_shtHorizPageBreakRows[j - 1] > this.m_shtHorizPageBreakRows[j])
									{
										int num5 = (int)this.m_shtHorizPageBreakRows[j - 1];
										this.m_shtHorizPageBreakRows[j - 1] = this.m_shtHorizPageBreakRows[j];
										this.m_shtHorizPageBreakRows[j] = (short)num5;
									}
								}
							}
							this.m_udtHORIZ_PAGE_BREAK.opcode = 27;
							this.m_udtHORIZ_PAGE_BREAK.length = 2 + this.m_shtNumHorizPageBreaks * 2;
							this.m_udtHORIZ_PAGE_BREAK.NumPageBreaks = this.m_shtNumHorizPageBreaks;
							FileSystem.FilePut((int)this.m_shtFileNumber, this.m_udtHORIZ_PAGE_BREAK, -1L);
							num6 = 1;
							num7 = (short)Information.UBound(this.m_shtHorizPageBreakRows, 1);
						}
						for (short num8 = num6; num8 <= num7; num8 += 1)
						{
							FileSystem.FilePut((int)this.m_shtFileNumber, this.MKI(ref this.m_shtHorizPageBreakRows[(int)num8]), -1L, false);
						}
					}
					FileSystem.FilePut((int)this.m_shtFileNumber, this.m_udtEND_FILE_MARKER, -1L);
					FileSystem.FileClose(new int[]
					{
						(int)this.m_shtFileNumber
					});
					result = 0;
				}
				else
				{
					result = -1;
				}
			}
			catch (Exception ex)
			{
				result = Information.Err().Number;
			}
			return result;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000023B8 File Offset: 0x000007B8
		private void Init()
		{
			this.m_udtBEG_FILE_MARKER.opcode = 9;
			this.m_udtBEG_FILE_MARKER.length = 4;
			this.m_udtBEG_FILE_MARKER.version = 2;
			this.m_udtBEG_FILE_MARKER.ftype = 10;
			this.m_udtEND_FILE_MARKER.opcode = 10;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000240C File Offset: 0x0000080C
		public cExcelFile()
		{
			this.Init();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002420 File Offset: 0x00000820
		public int InsertHorizPageBreak(ref int lrow)
		{
			checked
			{
				int number;
				try
				{
					short num;
					if (lrow > 32767)
					{
						num = (short)(lrow - 65536);
					}
					else
					{
						num = (short)lrow - 1;
					}
					this.m_shtNumHorizPageBreaks += 1;
					this.m_shtHorizPageBreakRows = (short[])Utils.CopyArray((Array)this.m_shtHorizPageBreakRows, new short[(int)(this.m_shtNumHorizPageBreaks + 1)]);
					this.m_shtHorizPageBreakRows[(int)this.m_shtNumHorizPageBreaks] = num;
				}
				catch (Exception ex)
				{
					number = Information.Err().Number;
				}
				return number;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000024C0 File Offset: 0x000008C0
		public int WriteValue(ref cExcelFile.ValueTypes ValueType, ref cExcelFile.CellFont CellFontUsed, ref cExcelFile.CellAlignment Alignment, ref cExcelFile.CellHiddenLocked HiddenLocked, ref int lrow, ref int lcol, ref object Value, ref int CellFormat = 0)
		{
			checked
			{
				int result;
				try
				{
					short row;
					if (lrow > 32767)
					{
						row = (short)(lrow - 65536);
					}
					else
					{
						row = (short)lrow - 1;
					}
					short col;
					if (lcol > 32767)
					{
						col = (short)(lcol - 65536);
					}
					else
					{
						col = (short)lcol - 1;
					}
					switch (ValueType)
					{
					case cExcelFile.ValueTypes.xlsInteger:
					{
						cExcelFile.tInteger tInteger;
						tInteger.opcode = 2;
						tInteger.length = 9;
						tInteger.row = row;
						tInteger.col = col;
						tInteger.rgbAttr1 = (byte)HiddenLocked;
						tInteger.rgbAttr2 = (byte)(CellFontUsed + CellFormat);
						tInteger.rgbAttr3 = (byte)Alignment;
						tInteger.intValue = ShortType.FromObject(Value);
						FileSystem.FilePut((int)this.m_shtFileNumber, tInteger, -1L);
						break;
					}
					case cExcelFile.ValueTypes.xlsNumber:
					{
						cExcelFile.tNumber tNumber;
						tNumber.opcode = 3;
						tNumber.length = 15;
						tNumber.row = row;
						tNumber.col = col;
						tNumber.rgbAttr1 = (byte)HiddenLocked;
						tNumber.rgbAttr2 = (byte)(CellFontUsed + CellFormat);
						tNumber.rgbAttr3 = (byte)Alignment;
						tNumber.NumberValue = DoubleType.FromObject(Value);
						FileSystem.FilePut((int)this.m_shtFileNumber, tNumber, -1L);
						break;
					}
					case cExcelFile.ValueTypes.xlsText:
					{
						string text = StringType.FromObject(Value);
						short num = (short)this.GetLength(text);
						cExcelFile.tText tText;
						tText.opcode = 4;
						tText.length = 10;
						tText.TextLength = (byte)num;
						tText.length = 8 + num;
						tText.row = row;
						tText.col = col;
						tText.rgbAttr1 = (byte)HiddenLocked;
						tText.rgbAttr2 = (byte)(CellFontUsed + CellFormat);
						tText.rgbAttr3 = (byte)Alignment;
						FileSystem.FilePut((int)this.m_shtFileNumber, tText, -1L);
						FileSystem.FilePut((int)this.m_shtFileNumber, text, -1L, false);
						break;
					}
					}
					result = 0;
				}
				catch (Exception ex)
				{
					result = Information.Err().Number;
				}
				return result;
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000026FC File Offset: 0x00000AFC
		public int SetMargin(ref cExcelFile.MarginTypes Margin, ref double MarginValue)
		{
			int result;
			try
			{
				cExcelFile.MARGIN_RECORD_LAYOUT margin_RECORD_LAYOUT;
				margin_RECORD_LAYOUT.opcode = checked((short)Margin);
				margin_RECORD_LAYOUT.length = 8;
				margin_RECORD_LAYOUT.MarginValue = MarginValue;
				FileSystem.FilePut((int)this.m_shtFileNumber, margin_RECORD_LAYOUT, -1L);
				result = 0;
			}
			catch (Exception ex)
			{
				result = Information.Err().Number;
			}
			return result;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002774 File Offset: 0x00000B74
		public int SetColumnWidth(ref byte FirstColumn, ref byte LastColumn, ref short WidthValue)
		{
			checked
			{
				int result;
				try
				{
					cExcelFile.COLWIDTH_RECORD colwidth_RECORD;
					colwidth_RECORD.opcode = 36;
					colwidth_RECORD.length = 4;
					colwidth_RECORD.col1 = FirstColumn - 1;
					colwidth_RECORD.col2 = LastColumn - 1;
					colwidth_RECORD.ColumnWidth = WidthValue * 256;
					FileSystem.FilePut((int)this.m_shtFileNumber, colwidth_RECORD, -1L);
					result = 0;
				}
				catch (Exception ex)
				{
					result = Information.Err().Number;
				}
				return result;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000280C File Offset: 0x00000C0C
		public short SetFont(ref string FontName, ref short FontHeight, ref cExcelFile.FontFormatting FontFormat)
		{
			checked
			{
				short result;
				try
				{
					short num = (short)this.GetLength(FontName);
					cExcelFile.FONT_RECORD font_RECORD;
					font_RECORD.opcode = 49;
					font_RECORD.length = 5 + num;
					font_RECORD.FontHeight = FontHeight * 20;
					font_RECORD.FontAttributes1 = (byte)FontFormat;
					font_RECORD.FontAttributes2 = 0;
					font_RECORD.FontNameLength = (byte)num;
					FileSystem.FilePut((int)this.m_shtFileNumber, font_RECORD, -1L);
					FileSystem.FilePut((int)this.m_shtFileNumber, FontName, -1L, false);
					result = 0;
				}
				catch (Exception ex)
				{
					result = (short)Information.Err().Number;
				}
				return result;
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000028C8 File Offset: 0x00000CC8
		public int SetHeader(ref string HeaderText)
		{
			checked
			{
				int result;
				try
				{
					short num = (short)this.GetLength(HeaderText);
					cExcelFile.HEADER_FOOTER_RECORD header_FOOTER_RECORD;
					header_FOOTER_RECORD.opcode = 20;
					header_FOOTER_RECORD.length = 1 + num;
					header_FOOTER_RECORD.TextLength = (byte)num;
					FileSystem.FilePut((int)this.m_shtFileNumber, header_FOOTER_RECORD, -1L);
					FileSystem.FilePut((int)this.m_shtFileNumber, HeaderText, -1L, false);
					result = 0;
				}
				catch (Exception ex)
				{
					result = Information.Err().Number;
				}
				return result;
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002964 File Offset: 0x00000D64
		public int SetFooter(ref string FooterText)
		{
			checked
			{
				int result;
				try
				{
					short num = (short)this.GetLength(FooterText);
					cExcelFile.HEADER_FOOTER_RECORD header_FOOTER_RECORD;
					header_FOOTER_RECORD.opcode = 21;
					header_FOOTER_RECORD.length = 1 + num;
					header_FOOTER_RECORD.TextLength = (byte)num;
					FileSystem.FilePut((int)this.m_shtFileNumber, header_FOOTER_RECORD, -1L);
					FileSystem.FilePut((int)this.m_shtFileNumber, FooterText, -1L, false);
					result = 0;
				}
				catch (Exception ex)
				{
					result = Information.Err().Number;
				}
				return result;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002A00 File Offset: 0x00000E00
		public int SetFilePassword(ref string PasswordText)
		{
			int result;
			try
			{
				short length = checked((short)this.GetLength(PasswordText));
				cExcelFile.PASSWORD_RECORD password_RECORD;
				password_RECORD.opcode = 47;
				password_RECORD.length = length;
				FileSystem.FilePut((int)this.m_shtFileNumber, password_RECORD, -1L);
				FileSystem.FilePut((int)this.m_shtFileNumber, PasswordText, -1L, false);
				result = 0;
			}
			catch (Exception ex)
			{
				result = Information.Err().Number;
			}
			return result;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002A90 File Offset: 0x00000E90
		private int WriteDefaultFormats()
		{
			string[] array = new string[24];
			string text = "\"";
			array[0] = "General";
			array[1] = "0";
			array[2] = "0.00";
			array[3] = "#,##0";
			array[4] = "#,##0.00";
			array[5] = string.Concat(new string[]
			{
				"#,##0\\ ",
				text,
				"$",
				text,
				";\\-#,##0\\ ",
				text,
				"$",
				text
			});
			array[6] = string.Concat(new string[]
			{
				"#,##0\\ ",
				text,
				"$",
				text,
				";[Red]\\-#,##0\\ ",
				text,
				"$",
				text
			});
			array[7] = string.Concat(new string[]
			{
				"#,##0.00\\ ",
				text,
				"$",
				text,
				";\\-#,##0.00\\ ",
				text,
				"$",
				text
			});
			array[8] = string.Concat(new string[]
			{
				"#,##0.00\\ ",
				text,
				"$",
				text,
				";[Red]\\-#,##0.00\\ ",
				text,
				"$",
				text
			});
			array[9] = "0%";
			array[10] = "0.00%";
			array[11] = "0.00E+00";
			array[12] = "dd/mm/yy";
			array[13] = "dd/\\ mmm\\ yy";
			array[14] = "dd/\\ mmm";
			array[15] = "mmm\\ yy";
			array[16] = "h:mm\\ AM/PM";
			array[17] = "h:mm:ss\\ AM/PM";
			array[18] = "hh:mm";
			array[19] = "hh:mm:ss";
			array[20] = "dd/mm/yy\\ hh:mm";
			array[21] = "##0.0E+0";
			array[22] = "mm:ss";
			array[23] = "@";
			cExcelFile.FORMAT_COUNT_RECORD format_COUNT_RECORD;
			format_COUNT_RECORD.opcode = 31;
			format_COUNT_RECORD.length = 2;
			checked
			{
				format_COUNT_RECORD.Count = (short)Information.UBound(array, 1);
				FileSystem.FilePut((int)this.m_shtFileNumber, format_COUNT_RECORD, -1L);
				int num = Information.LBound(array, 1);
				int num2 = Information.UBound(array, 1);
				for (int i = num; i <= num2; i++)
				{
					int num3 = Strings.Len(array[i]);
					cExcelFile.FORMAT_RECORD format_RECORD;
					format_RECORD.opcode = 30;
					format_RECORD.length = (short)(num3 + 1);
					format_RECORD.FormatLenght = (byte)((short)num3);
					FileSystem.FilePut((int)this.m_shtFileNumber, format_RECORD, -1L);
					int num4 = 1;
					int num5 = num3;
					for (int j = num4; j <= num5; j++)
					{
						byte value = (byte)Strings.Asc(Strings.Mid(array[i], j, 1));
						FileSystem.FilePut((int)this.m_shtFileNumber, value, -1L);
					}
				}
				int result;
				return result;
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002DB8 File Offset: 0x000011B8
		private string MKI(ref short x)
		{
			string result = Strings.Space(2);
			cExcelFile.CopyMemory(ref result, ref x, 2);
			return result;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002DDC File Offset: 0x000011DC
		private int GetLength(string strText)
		{
			return Encoding.Default.GetBytes(strText).Length;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002E00 File Offset: 0x00001200
		public int SetDefaultRowHeight(int HeightValue)
		{
			int result;
			try
			{
				cExcelFile.DEF_ROWHEIGHT_RECORD def_ROWHEIGHT_RECORD;
				def_ROWHEIGHT_RECORD.opcode = 37;
				def_ROWHEIGHT_RECORD.length = 2;
				def_ROWHEIGHT_RECORD.RowHeight = checked(HeightValue * 20);
				FileSystem.FilePut((int)this.m_shtFileNumber, def_ROWHEIGHT_RECORD, -1L);
				result = 0;
			}
			catch (Exception ex)
			{
				result = Information.Err().Number;
			}
			return result;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002E78 File Offset: 0x00001278
		public int SetRowHeight(int Row, short HeightValue)
		{
			checked
			{
				int result;
				try
				{
					int rowNumber;
					if (Row > 32767)
					{
						rowNumber = Row - 65536;
					}
					else
					{
						rowNumber = Row - 1;
					}
					cExcelFile.ROW_HEIGHT_RECORD row_HEIGHT_RECORD;
					row_HEIGHT_RECORD.opcode = 8;
					row_HEIGHT_RECORD.length = 16;
					row_HEIGHT_RECORD.RowNumber = rowNumber;
					row_HEIGHT_RECORD.FirstColumn = 0;
					row_HEIGHT_RECORD.LastColumn = 256;
					row_HEIGHT_RECORD.RowHeight = (int)(HeightValue * 20);
					row_HEIGHT_RECORD.@internal = 0;
					row_HEIGHT_RECORD.DefaultAttributes = 0;
					row_HEIGHT_RECORD.FileOffset = 0;
					row_HEIGHT_RECORD.rgbAttr1 = 0;
					row_HEIGHT_RECORD.rgbAttr2 = 0;
					row_HEIGHT_RECORD.rgbAttr3 = 0;
					FileSystem.FilePut((int)this.m_shtFileNumber, row_HEIGHT_RECORD, -1L);
					result = 0;
				}
				catch (Exception ex)
				{
					result = Information.Err().Number;
				}
				return result;
			}
		}

		// Token: 0x04000001 RID: 1
		private short m_shtFileNumber;

		// Token: 0x04000002 RID: 2
		private cExcelFile.BEG_FILE_RECORD m_udtBEG_FILE_MARKER;

		// Token: 0x04000003 RID: 3
		private cExcelFile.END_FILE_RECORD m_udtEND_FILE_MARKER;

		// Token: 0x04000004 RID: 4
		private cExcelFile.HPAGE_BREAK_RECORD m_udtHORIZ_PAGE_BREAK;

		// Token: 0x04000005 RID: 5
		private short[] m_shtHorizPageBreakRows;

		// Token: 0x04000006 RID: 6
		private short m_shtNumHorizPageBreaks;

		// Token: 0x02000003 RID: 3
		public enum ValueTypes
		{
			// Token: 0x04000008 RID: 8
			xlsInteger,
			// Token: 0x04000009 RID: 9
			xlsNumber,
			// Token: 0x0400000A RID: 10
			xlsText
		}

		// Token: 0x02000004 RID: 4
		public enum CellAlignment
		{
			// Token: 0x0400000C RID: 12
			xlsGeneralAlign,
			// Token: 0x0400000D RID: 13
			xlsLeftAlign,
			// Token: 0x0400000E RID: 14
			xlsCentreAlign,
			// Token: 0x0400000F RID: 15
			xlsRightAlign,
			// Token: 0x04000010 RID: 16
			xlsFillCell,
			// Token: 0x04000011 RID: 17
			xlsLeftBorder = 8,
			// Token: 0x04000012 RID: 18
			xlsRightBorder = 16,
			// Token: 0x04000013 RID: 19
			xlsTopBorder = 32,
			// Token: 0x04000014 RID: 20
			xlsBottomBorder = 64,
			// Token: 0x04000015 RID: 21
			xlsShaded = 128
		}

		// Token: 0x02000005 RID: 5
		public enum CellFont
		{
			// Token: 0x04000017 RID: 23
			xlsFont0,
			// Token: 0x04000018 RID: 24
			xlsFont1 = 64,
			// Token: 0x04000019 RID: 25
			xlsFont2 = 128,
			// Token: 0x0400001A RID: 26
			xlsFont3 = 192
		}

		// Token: 0x02000006 RID: 6
		public enum CellHiddenLocked
		{
			// Token: 0x0400001C RID: 28
			xlsNormal,
			// Token: 0x0400001D RID: 29
			xlsLocked = 64,
			// Token: 0x0400001E RID: 30
			xlsHidden = 128
		}

		// Token: 0x02000007 RID: 7
		public enum MarginTypes
		{
			// Token: 0x04000020 RID: 32
			xlsLeftMargin = 38,
			// Token: 0x04000021 RID: 33
			xlsRightMargin,
			// Token: 0x04000022 RID: 34
			xlsTopMargin,
			// Token: 0x04000023 RID: 35
			xlsBottomMargin
		}

		// Token: 0x02000008 RID: 8
		public enum FontFormatting
		{
			// Token: 0x04000025 RID: 37
			xlsNoFormat,
			// Token: 0x04000026 RID: 38
			xlsBold,
			// Token: 0x04000027 RID: 39
			xlsItalic,
			// Token: 0x04000028 RID: 40
			xlsUnderline = 4,
			// Token: 0x04000029 RID: 41
			xlsStrikeout = 8
		}

		// Token: 0x02000009 RID: 9
		private struct FONT_RECORD
		{
			// Token: 0x0400002A RID: 42
			public short opcode;

			// Token: 0x0400002B RID: 43
			public short length;

			// Token: 0x0400002C RID: 44
			public short FontHeight;

			// Token: 0x0400002D RID: 45
			public byte FontAttributes1;

			// Token: 0x0400002E RID: 46
			public byte FontAttributes2;

			// Token: 0x0400002F RID: 47
			public byte FontNameLength;
		}

		// Token: 0x0200000A RID: 10
		private struct PASSWORD_RECORD
		{
			// Token: 0x04000030 RID: 48
			public short opcode;

			// Token: 0x04000031 RID: 49
			public short length;
		}

		// Token: 0x0200000B RID: 11
		private struct HEADER_FOOTER_RECORD
		{
			// Token: 0x04000032 RID: 50
			public short opcode;

			// Token: 0x04000033 RID: 51
			public short length;

			// Token: 0x04000034 RID: 52
			public byte TextLength;
		}

		// Token: 0x0200000C RID: 12
		private struct PROTECT_SPREADSHEET_RECORD
		{
			// Token: 0x04000035 RID: 53
			public short opcode;

			// Token: 0x04000036 RID: 54
			public short length;

			// Token: 0x04000037 RID: 55
			public short Protect;
		}

		// Token: 0x0200000D RID: 13
		private struct FORMAT_COUNT_RECORD
		{
			// Token: 0x04000038 RID: 56
			public short opcode;

			// Token: 0x04000039 RID: 57
			public short length;

			// Token: 0x0400003A RID: 58
			public short Count;
		}

		// Token: 0x0200000E RID: 14
		private struct FORMAT_RECORD
		{
			// Token: 0x0400003B RID: 59
			public short opcode;

			// Token: 0x0400003C RID: 60
			public short length;

			// Token: 0x0400003D RID: 61
			public byte FormatLenght;
		}

		// Token: 0x0200000F RID: 15
		private struct COLWIDTH_RECORD
		{
			// Token: 0x0400003E RID: 62
			public short opcode;

			// Token: 0x0400003F RID: 63
			public short length;

			// Token: 0x04000040 RID: 64
			public byte col1;

			// Token: 0x04000041 RID: 65
			public byte col2;

			// Token: 0x04000042 RID: 66
			public short ColumnWidth;
		}

		// Token: 0x02000010 RID: 16
		private struct BEG_FILE_RECORD
		{
			// Token: 0x04000043 RID: 67
			public short opcode;

			// Token: 0x04000044 RID: 68
			public short length;

			// Token: 0x04000045 RID: 69
			public short version;

			// Token: 0x04000046 RID: 70
			public short ftype;
		}

		// Token: 0x02000011 RID: 17
		private struct END_FILE_RECORD
		{
			// Token: 0x04000047 RID: 71
			public short opcode;

			// Token: 0x04000048 RID: 72
			public short length;
		}

		// Token: 0x02000012 RID: 18
		private struct PRINT_GRIDLINES_RECORD
		{
			// Token: 0x04000049 RID: 73
			public short opcode;

			// Token: 0x0400004A RID: 74
			public short length;

			// Token: 0x0400004B RID: 75
			public short PrintFlag;
		}

		// Token: 0x02000013 RID: 19
		private struct tInteger
		{
			// Token: 0x0400004C RID: 76
			public short opcode;

			// Token: 0x0400004D RID: 77
			public short length;

			// Token: 0x0400004E RID: 78
			public short row;

			// Token: 0x0400004F RID: 79
			public short col;

			// Token: 0x04000050 RID: 80
			public byte rgbAttr1;

			// Token: 0x04000051 RID: 81
			public byte rgbAttr2;

			// Token: 0x04000052 RID: 82
			public byte rgbAttr3;

			// Token: 0x04000053 RID: 83
			public short intValue;
		}

		// Token: 0x02000014 RID: 20
		private struct tNumber
		{
			// Token: 0x04000054 RID: 84
			public short opcode;

			// Token: 0x04000055 RID: 85
			public short length;

			// Token: 0x04000056 RID: 86
			public short row;

			// Token: 0x04000057 RID: 87
			public short col;

			// Token: 0x04000058 RID: 88
			public byte rgbAttr1;

			// Token: 0x04000059 RID: 89
			public byte rgbAttr2;

			// Token: 0x0400005A RID: 90
			public byte rgbAttr3;

			// Token: 0x0400005B RID: 91
			public double NumberValue;
		}

		// Token: 0x02000015 RID: 21
		private struct tText
		{
			// Token: 0x0400005C RID: 92
			public short opcode;

			// Token: 0x0400005D RID: 93
			public short length;

			// Token: 0x0400005E RID: 94
			public short row;

			// Token: 0x0400005F RID: 95
			public short col;

			// Token: 0x04000060 RID: 96
			public byte rgbAttr1;

			// Token: 0x04000061 RID: 97
			public byte rgbAttr2;

			// Token: 0x04000062 RID: 98
			public byte rgbAttr3;

			// Token: 0x04000063 RID: 99
			public byte TextLength;
		}

		// Token: 0x02000016 RID: 22
		private struct MARGIN_RECORD_LAYOUT
		{
			// Token: 0x04000064 RID: 100
			public short opcode;

			// Token: 0x04000065 RID: 101
			public short length;

			// Token: 0x04000066 RID: 102
			public double MarginValue;
		}

		// Token: 0x02000017 RID: 23
		private struct HPAGE_BREAK_RECORD
		{
			// Token: 0x04000067 RID: 103
			public short opcode;

			// Token: 0x04000068 RID: 104
			public short length;

			// Token: 0x04000069 RID: 105
			public short NumPageBreaks;
		}

		// Token: 0x02000018 RID: 24
		private struct DEF_ROWHEIGHT_RECORD
		{
			// Token: 0x0400006A RID: 106
			public int opcode;

			// Token: 0x0400006B RID: 107
			public int length;

			// Token: 0x0400006C RID: 108
			public int RowHeight;
		}

		// Token: 0x02000019 RID: 25
		private struct ROW_HEIGHT_RECORD
		{
			// Token: 0x0400006D RID: 109
			public int opcode;

			// Token: 0x0400006E RID: 110
			public int length;

			// Token: 0x0400006F RID: 111
			public int RowNumber;

			// Token: 0x04000070 RID: 112
			public int FirstColumn;

			// Token: 0x04000071 RID: 113
			public int LastColumn;

			// Token: 0x04000072 RID: 114
			public int RowHeight;

			// Token: 0x04000073 RID: 115
			public int @internal;

			// Token: 0x04000074 RID: 116
			public byte DefaultAttributes;

			// Token: 0x04000075 RID: 117
			public int FileOffset;

			// Token: 0x04000076 RID: 118
			public byte rgbAttr1;

			// Token: 0x04000077 RID: 119
			public byte rgbAttr2;

			// Token: 0x04000078 RID: 120
			public byte rgbAttr3;
		}
	}
}
