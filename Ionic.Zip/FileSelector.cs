using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.RegularExpressions;
using Ionic.Zip;

namespace Ionic
{
	// Token: 0x02000016 RID: 22
	public class FileSelector
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x0000420C File Offset: 0x0000240C
		public FileSelector(string selectionCriteria) : this(selectionCriteria, true)
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004218 File Offset: 0x00002418
		public FileSelector(string selectionCriteria, bool traverseDirectoryReparsePoints)
		{
			if (!string.IsNullOrEmpty(selectionCriteria))
			{
				this._Criterion = FileSelector._ParseCriterion(selectionCriteria);
			}
			this.TraverseReparsePoints = traverseDirectoryReparsePoints;
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00004240 File Offset: 0x00002440
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x0000425C File Offset: 0x0000245C
		public string SelectionCriteria
		{
			get
			{
				if (this._Criterion == null)
				{
					return null;
				}
				return this._Criterion.ToString();
			}
			set
			{
				if (value == null)
				{
					this._Criterion = null;
					return;
				}
				if (value.Trim() == "")
				{
					this._Criterion = null;
					return;
				}
				this._Criterion = FileSelector._ParseCriterion(value);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004298 File Offset: 0x00002498
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000042A0 File Offset: 0x000024A0
		public bool TraverseReparsePoints { get; set; }

		// Token: 0x060000B9 RID: 185 RVA: 0x000042AC File Offset: 0x000024AC
		private static SelectionCriterion _ParseCriterion(string s)
		{
			if (s == null)
			{
				return null;
			}
			string[][] array = new string[][]
			{
				new string[]
				{
					"\\(\\(",
					"( ("
				},
				new string[]
				{
					"\\)\\)",
					") )"
				},
				new string[]
				{
					"\\((\\S)",
					"( $1"
				},
				new string[]
				{
					"(\\S)\\)",
					"$1 )"
				},
				new string[]
				{
					"(\\S)\\(",
					"$1 ("
				},
				new string[]
				{
					"\\)(\\S)",
					") $1"
				},
				new string[]
				{
					"([^ ]+)>([^ ]+)",
					"$1 > $2"
				},
				new string[]
				{
					"([^ ]+)<([^ ]+)",
					"$1 < $2"
				},
				new string[]
				{
					"([^ ]+)!=([^ ]+)",
					"$1 != $2"
				},
				new string[]
				{
					"([^ ]+)=([^ ]+)",
					"$1 = $2"
				}
			};
			for (int i = 0; i < array.Length; i++)
			{
				Regex regex = new Regex(array[i][0]);
				s = regex.Replace(s, array[i][1]);
			}
			if (s.IndexOf(" ") == -1)
			{
				s = "name = " + s;
			}
			string[] array2 = s.Trim().Split(new char[]
			{
				' ',
				'\t'
			});
			if (array2.Length < 3)
			{
				throw new ArgumentException(s);
			}
			SelectionCriterion selectionCriterion = null;
			Stack<FileSelector.ParseState> stack = new Stack<FileSelector.ParseState>();
			Stack<SelectionCriterion> stack2 = new Stack<SelectionCriterion>();
			stack.Push(FileSelector.ParseState.Start);
			int j = 0;
			while (j < array2.Length)
			{
				string text = array2[j].ToLower();
				string key;
				if ((key = text) != null)
				{
					if (<PrivateImplementationDetails>{B2BB8123-B1B4-48D4-ADE4-81B392F8A34B}.$$method0x60000b9-1 == null)
					{
						<PrivateImplementationDetails>{B2BB8123-B1B4-48D4-ADE4-81B392F8A34B}.$$method0x60000b9-1 = new Dictionary<string, int>(16)
						{
							{
								"and",
								0
							},
							{
								"xor",
								1
							},
							{
								"or",
								2
							},
							{
								"(",
								3
							},
							{
								")",
								4
							},
							{
								"atime",
								5
							},
							{
								"ctime",
								6
							},
							{
								"mtime",
								7
							},
							{
								"length",
								8
							},
							{
								"size",
								9
							},
							{
								"filename",
								10
							},
							{
								"name",
								11
							},
							{
								"attrs",
								12
							},
							{
								"attributes",
								13
							},
							{
								"type",
								14
							},
							{
								"",
								15
							}
						};
					}
					int num;
					if (<PrivateImplementationDetails>{B2BB8123-B1B4-48D4-ADE4-81B392F8A34B}.$$method0x60000b9-1.TryGetValue(key, out num))
					{
						FileSelector.ParseState parseState;
						switch (num)
						{
						case 0:
						case 1:
						case 2:
						{
							parseState = stack.Peek();
							if (parseState != FileSelector.ParseState.CriterionDone)
							{
								throw new ArgumentException(string.Join(" ", array2, j, array2.Length - j));
							}
							if (array2.Length <= j + 3)
							{
								throw new ArgumentException(string.Join(" ", array2, j, array2.Length - j));
							}
							LogicalConjunction conjunction = (LogicalConjunction)Enum.Parse(typeof(LogicalConjunction), array2[j].ToUpper());
							selectionCriterion = new CompoundCriterion
							{
								Left = selectionCriterion,
								Right = null,
								Conjunction = conjunction
							};
							stack.Push(parseState);
							stack.Push(FileSelector.ParseState.ConjunctionPending);
							stack2.Push(selectionCriterion);
							break;
						}
						case 3:
							parseState = stack.Peek();
							if (parseState != FileSelector.ParseState.Start && parseState != FileSelector.ParseState.ConjunctionPending && parseState != FileSelector.ParseState.OpenParen)
							{
								throw new ArgumentException(string.Join(" ", array2, j, array2.Length - j));
							}
							if (array2.Length <= j + 4)
							{
								throw new ArgumentException(string.Join(" ", array2, j, array2.Length - j));
							}
							stack.Push(FileSelector.ParseState.OpenParen);
							break;
						case 4:
							parseState = stack.Pop();
							if (stack.Peek() != FileSelector.ParseState.OpenParen)
							{
								throw new ArgumentException(string.Join(" ", array2, j, array2.Length - j));
							}
							stack.Pop();
							stack.Push(FileSelector.ParseState.CriterionDone);
							break;
						case 5:
						case 6:
						case 7:
						{
							if (array2.Length <= j + 2)
							{
								throw new ArgumentException(string.Join(" ", array2, j, array2.Length - j));
							}
							DateTime dateTime;
							try
							{
								dateTime = DateTime.ParseExact(array2[j + 2], "yyyy-MM-dd-HH:mm:ss", null);
							}
							catch (FormatException)
							{
								try
								{
									dateTime = DateTime.ParseExact(array2[j + 2], "yyyy/MM/dd-HH:mm:ss", null);
								}
								catch (FormatException)
								{
									try
									{
										dateTime = DateTime.ParseExact(array2[j + 2], "yyyy/MM/dd", null);
									}
									catch (FormatException)
									{
										try
										{
											dateTime = DateTime.ParseExact(array2[j + 2], "MM/dd/yyyy", null);
										}
										catch (FormatException)
										{
											dateTime = DateTime.ParseExact(array2[j + 2], "yyyy-MM-dd", null);
										}
									}
								}
							}
							dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Local).ToUniversalTime();
							selectionCriterion = new TimeCriterion
							{
								Which = (WhichTime)Enum.Parse(typeof(WhichTime), array2[j]),
								Operator = (ComparisonOperator)EnumUtil.Parse(typeof(ComparisonOperator), array2[j + 1]),
								Time = dateTime
							};
							j += 2;
							stack.Push(FileSelector.ParseState.CriterionDone);
							break;
						}
						case 8:
						case 9:
						{
							if (array2.Length <= j + 2)
							{
								throw new ArgumentException(string.Join(" ", array2, j, array2.Length - j));
							}
							string text2 = array2[j + 2];
							long size;
							if (text2.ToUpper().EndsWith("K"))
							{
								size = long.Parse(text2.Substring(0, text2.Length - 1)) * 1024L;
							}
							else if (text2.ToUpper().EndsWith("KB"))
							{
								size = long.Parse(text2.Substring(0, text2.Length - 2)) * 1024L;
							}
							else if (text2.ToUpper().EndsWith("M"))
							{
								size = long.Parse(text2.Substring(0, text2.Length - 1)) * 1024L * 1024L;
							}
							else if (text2.ToUpper().EndsWith("MB"))
							{
								size = long.Parse(text2.Substring(0, text2.Length - 2)) * 1024L * 1024L;
							}
							else if (text2.ToUpper().EndsWith("G"))
							{
								size = long.Parse(text2.Substring(0, text2.Length - 1)) * 1024L * 1024L * 1024L;
							}
							else if (text2.ToUpper().EndsWith("GB"))
							{
								size = long.Parse(text2.Substring(0, text2.Length - 2)) * 1024L * 1024L * 1024L;
							}
							else
							{
								size = long.Parse(array2[j + 2]);
							}
							selectionCriterion = new SizeCriterion
							{
								Size = size,
								Operator = (ComparisonOperator)EnumUtil.Parse(typeof(ComparisonOperator), array2[j + 1])
							};
							j += 2;
							stack.Push(FileSelector.ParseState.CriterionDone);
							break;
						}
						case 10:
						case 11:
						{
							if (array2.Length <= j + 2)
							{
								throw new ArgumentException(string.Join(" ", array2, j, array2.Length - j));
							}
							ComparisonOperator comparisonOperator = (ComparisonOperator)EnumUtil.Parse(typeof(ComparisonOperator), array2[j + 1]);
							if (comparisonOperator != ComparisonOperator.NotEqualTo && comparisonOperator != ComparisonOperator.EqualTo)
							{
								throw new ArgumentException(string.Join(" ", array2, j, array2.Length - j));
							}
							string text3 = array2[j + 2];
							if (text3.StartsWith("'"))
							{
								int num2 = j;
								if (!text3.EndsWith("'"))
								{
									for (;;)
									{
										j++;
										if (array2.Length <= j + 2)
										{
											break;
										}
										text3 = text3 + " " + array2[j + 2];
										if (array2[j + 2].EndsWith("'"))
										{
											goto IL_8EA;
										}
									}
									throw new ArgumentException(string.Join(" ", array2, num2, array2.Length - num2));
								}
								IL_8EA:
								text3 = text3.Substring(1, text3.Length - 2);
							}
							selectionCriterion = new NameCriterion
							{
								MatchingFileSpec = text3,
								Operator = comparisonOperator
							};
							j += 2;
							stack.Push(FileSelector.ParseState.CriterionDone);
							break;
						}
						case 12:
						case 13:
						case 14:
						{
							if (array2.Length <= j + 2)
							{
								throw new ArgumentException(string.Join(" ", array2, j, array2.Length - j));
							}
							ComparisonOperator comparisonOperator2 = (ComparisonOperator)EnumUtil.Parse(typeof(ComparisonOperator), array2[j + 1]);
							if (comparisonOperator2 != ComparisonOperator.NotEqualTo && comparisonOperator2 != ComparisonOperator.EqualTo)
							{
								throw new ArgumentException(string.Join(" ", array2, j, array2.Length - j));
							}
							selectionCriterion = ((text == "type") ? new TypeCriterion
							{
								AttributeString = array2[j + 2],
								Operator = comparisonOperator2
							} : new AttributesCriterion
							{
								AttributeString = array2[j + 2],
								Operator = comparisonOperator2
							});
							j += 2;
							stack.Push(FileSelector.ParseState.CriterionDone);
							break;
						}
						case 15:
							stack.Push(FileSelector.ParseState.Whitespace);
							break;
						default:
							goto IL_A15;
						}
						parseState = stack.Peek();
						if (parseState == FileSelector.ParseState.CriterionDone)
						{
							stack.Pop();
							if (stack.Peek() == FileSelector.ParseState.ConjunctionPending)
							{
								while (stack.Peek() == FileSelector.ParseState.ConjunctionPending)
								{
									CompoundCriterion compoundCriterion = stack2.Pop() as CompoundCriterion;
									compoundCriterion.Right = selectionCriterion;
									selectionCriterion = compoundCriterion;
									stack.Pop();
									parseState = stack.Pop();
									if (parseState != FileSelector.ParseState.CriterionDone)
									{
										throw new ArgumentException("??");
									}
								}
							}
							else
							{
								stack.Push(FileSelector.ParseState.CriterionDone);
							}
						}
						if (parseState == FileSelector.ParseState.Whitespace)
						{
							stack.Pop();
						}
						j++;
						continue;
					}
				}
				IL_A15:
				throw new ArgumentException("'" + array2[j] + "'");
			}
			return selectionCriterion;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004DC0 File Offset: 0x00002FC0
		public override string ToString()
		{
			return "FileSelector(" + this._Criterion.ToString() + ")";
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004DDC File Offset: 0x00002FDC
		private bool Evaluate(string filename)
		{
			return this._Criterion.Evaluate(filename);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004DFC File Offset: 0x00002FFC
		public ICollection<string> SelectFiles(string directory)
		{
			return this.SelectFiles(directory, false);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004E08 File Offset: 0x00003008
		public ReadOnlyCollection<string> SelectFiles(string directory, bool recurseDirectories)
		{
			if (this._Criterion == null)
			{
				throw new ArgumentException("SelectionCriteria has not been set");
			}
			List<string> list = new List<string>();
			try
			{
				if (Directory.Exists(directory))
				{
					string[] files = Directory.GetFiles(directory);
					foreach (string text in files)
					{
						if (this.Evaluate(text))
						{
							list.Add(text);
						}
					}
					if (recurseDirectories)
					{
						string[] directories = Directory.GetDirectories(directory);
						foreach (string text2 in directories)
						{
							if (this.TraverseReparsePoints || (File.GetAttributes(text2) & FileAttributes.ReparsePoint) == (FileAttributes)0)
							{
								list.AddRange(this.SelectFiles(text2, recurseDirectories));
							}
						}
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (IOException)
			{
			}
			return list.AsReadOnly();
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004F00 File Offset: 0x00003100
		private bool Evaluate(ZipEntry entry)
		{
			return this._Criterion.Evaluate(entry);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004F20 File Offset: 0x00003120
		public ICollection<ZipEntry> SelectEntries(ZipFile zip)
		{
			List<ZipEntry> list = new List<ZipEntry>();
			foreach (ZipEntry zipEntry in zip)
			{
				if (this.Evaluate(zipEntry))
				{
					list.Add(zipEntry);
				}
			}
			return list;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004F84 File Offset: 0x00003184
		public ICollection<ZipEntry> SelectEntries(ZipFile zip, string directoryPathInArchive)
		{
			List<ZipEntry> list = new List<ZipEntry>();
			string text = (directoryPathInArchive == null) ? null : directoryPathInArchive.Replace("/", "\\");
			if (text != null)
			{
				while (text.EndsWith("\\"))
				{
					text = text.Substring(0, text.Length - 1);
				}
			}
			foreach (ZipEntry zipEntry in zip)
			{
				if ((directoryPathInArchive == null || Path.GetDirectoryName(zipEntry.FileName) == directoryPathInArchive || Path.GetDirectoryName(zipEntry.FileName) == text) && this.Evaluate(zipEntry))
				{
					list.Add(zipEntry);
				}
			}
			return list;
		}

		// Token: 0x04000073 RID: 115
		internal SelectionCriterion _Criterion;

		// Token: 0x02000059 RID: 89
		private enum ParseState
		{
			// Token: 0x040002DC RID: 732
			Start,
			// Token: 0x040002DD RID: 733
			OpenParen,
			// Token: 0x040002DE RID: 734
			CriterionDone,
			// Token: 0x040002DF RID: 735
			ConjunctionPending,
			// Token: 0x040002E0 RID: 736
			Whitespace
		}
	}
}
