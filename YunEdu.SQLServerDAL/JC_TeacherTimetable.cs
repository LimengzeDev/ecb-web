using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000039 RID: 57
	public class JC_TeacherTimetable : IJC_TeacherTimetable
	{
		// Token: 0x06000315 RID: 789 RVA: 0x000341AC File Offset: 0x000323AC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_TeacherTimetable");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00034214 File Offset: 0x00032414
		public bool Add(JC_TeacherTimetable model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_TeacherTimetable(");
			stringBuilder.Append("ID,ColumnID,ColumnPath,TeacherNo,ClassID,SchoolYear,TermID,Weekday,Class,SubjectCode)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnID,@ColumnPath,@TeacherNo,@ClassID,@SchoolYear,@TermID,@Weekday,@Class,@SubjectCode)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Class", SqlDbType.Int, 4),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TeacherNo;
			array[4].Value = model.ClassID;
			array[5].Value = model.SchoolYear;
			array[6].Value = model.TermID;
			array[7].Value = model.Weekday;
			array[8].Value = model.Class;
			array[9].Value = model.SubjectCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x000343F0 File Offset: 0x000325F0
		public bool Update(JC_TeacherTimetable model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_TeacherTimetable set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TeacherNo=@TeacherNo,");
			stringBuilder.Append("ClassID=@ClassID,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("Weekday=@Weekday,");
			stringBuilder.Append("Class=@Class,");
			stringBuilder.Append("SubjectCode=@SubjectCode");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Class", SqlDbType.Int, 4),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TeacherNo;
			array[3].Value = model.ClassID;
			array[4].Value = model.SchoolYear;
			array[5].Value = model.TermID;
			array[6].Value = model.Weekday;
			array[7].Value = model.Class;
			array[8].Value = model.SubjectCode;
			array[9].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00034620 File Offset: 0x00032820
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherTimetable ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000346A0 File Offset: 0x000328A0
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherTimetable ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x000346FC File Offset: 0x000328FC
		public JC_TeacherTimetable GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from JC_TeacherTimetable ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_TeacherTimetable jc_TeacherTimetable = new JC_TeacherTimetable();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_TeacherTimetable result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x000347B4 File Offset: 0x000329B4
		public JC_TeacherTimetable DataRowToModel(DataRow row)
		{
			JC_TeacherTimetable jc_TeacherTimetable = new JC_TeacherTimetable();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_TeacherTimetable.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_TeacherTimetable.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_TeacherTimetable.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TeacherNo"] != null)
				{
					jc_TeacherTimetable.TeacherNo = row["TeacherNo"].ToString();
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_TeacherTimetable.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					jc_TeacherTimetable.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_TeacherTimetable.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["Weekday"] != null && row["Weekday"].ToString() != "")
				{
					jc_TeacherTimetable.Weekday = new int?(int.Parse(row["Weekday"].ToString()));
				}
				if (row["Class"] != null && row["Class"].ToString() != "")
				{
					jc_TeacherTimetable.Class = new int?(int.Parse(row["Class"].ToString()));
				}
				if (row["SubjectCode"] != null)
				{
					jc_TeacherTimetable.SubjectCode = row["SubjectCode"].ToString();
				}
			}
			return jc_TeacherTimetable;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00034A78 File Offset: 0x00032C78
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_TeacherTimetable ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00034AE0 File Offset: 0x00032CE0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_TeacherTimetable ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00034B8C File Offset: 0x00032D8C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TeacherTimetable ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00034C00 File Offset: 0x00032E00
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_TeacherTimetable T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00034CC4 File Offset: 0x00032EC4
		public JC_TeacherTimetable GetModel(Guid ClassID, Guid TermID, int Weekday, int Class)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from JC_TeacherTimetable ");
			stringBuilder.Append(" where ClassID=@ClassID AND TermID=@TermID AND Weekday=@Weekday AND Class=@Class ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.Int, 4),
				new SqlParameter("@Class", SqlDbType.Int, 4)
			};
			array[0].Value = ClassID;
			array[1].Value = TermID;
			array[2].Value = Weekday;
			array[3].Value = Class;
			JC_TeacherTimetable jc_TeacherTimetable = new JC_TeacherTimetable();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_TeacherTimetable result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00034DDC File Offset: 0x00032FDC
		public DataTable GetTeacherTimetable(Guid TermID, string TeacherNo)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Class", typeof(int));
			dataTable.Columns.Add("Weekday", typeof(int));
			dataTable.Columns.Add("ClassName", typeof(string));
			dataTable.Columns.Add("SubjectName", typeof(string));
			dataTable.Columns.Add("IsMajor", typeof(bool));
			dataTable.Columns.Add("UpTime", typeof(DateTime));
			dataTable.Columns.Add("DnTime", typeof(DateTime));
			JC_TermInfos model = new JC_TermInfos().GetModel(TermID);
			if (model != null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				DataTable dataTable2 = GetRecordByPageOrder.GetModel("Site_Dictionary", "DictText,DictValue", "DictTypeId=28", null).Tables[0];
				dataTable2.PrimaryKey = new DataColumn[]
				{
					dataTable2.Columns["DictValue"]
				};
				JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
				DataTable dataTable3 = jc_ClassInfos.GetList(string.Concat(new object[]
				{
					"SchoolId=",
					model.SchoolColumnId,
					" AND SchoolYear='",
					model.SchoolYear,
					"'AND TeacherNo='",
					TeacherNo,
					"'"
				}), "ID,ClassName", "").Tables[0];
				dataTable3.PrimaryKey = new DataColumn[]
				{
					dataTable3.Columns["ID"]
				};
				DataTable dataTable4 = new JC_Subjects().GetList(string.Concat(new object[]
				{
					"TermID='",
					model.ID,
					"'AND TeacherNo='",
					TeacherNo,
					"'AND StatusCode='1'"
				})).Tables[0];
				dataTable4.PrimaryKey = new DataColumn[]
				{
					dataTable4.Columns["ClassID"],
					dataTable4.Columns["SubjectCode"]
				};
				DataTable dataTable5 = new JC_TimetableConfig().GetList(string.Format("TermID='{0}'AND GradeId IN(SELECT distinct GradeID FROM JC_ClassInfos WHERE SchoolYear='{1}'AND TeacherNo='{2}'UNION SELECT distinct GradeID FROM JC_Subjects WHERE TermID='{0}'AND TeacherNo='{2}'AND StatusCode='1')", model.ID, model.SchoolYear, TeacherNo)).Tables[0];
				JC_Timetable jc_Timetable = new JC_Timetable();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("SELECT JC_Timetable.GradeID,JC_Timetable.ClassID,Weekday,Class0,Class1,Class2,Class3,Class4,Class5,Class6,Class7,Class8,Class9,Class10,Class11,Class12 FROM JC_Timetable ");
				stringBuilder.AppendFormat("WHERE(ISNULL(Class0,'')!=''OR ISNULL(Class1,'')!=''OR ISNULL(Class2,'')!=''OR ISNULL(Class3,'')!=''OR ISNULL(Class4,'')!=''OR ISNULL(Class5,'')!=''OR ISNULL(Class6,'')!=''OR ISNULL(Class7,'')!=''OR ISNULL(Class8,'')!=''OR ISNULL(Class9,'')!=''OR ISNULL(Class10,'')!=''OR ISNULL(Class11,'')!=''OR ISNULL(Class12,'')!='')AND(ClassID IN(SELECT DISTINCT ClassID FROM JC_Subjects WHERE TeacherNo='{0}'AND TermID=JC_Timetable.TermID)OR ClassID IN(SELECT ID FROM JC_ClassInfos WHERE TeacherNo='{0}'AND SchoolYear=JC_Timetable.SchoolYear))AND TermID='{1}'", TeacherNo, model.ID);
				DataTable dataTable6 = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
				foreach (object obj in dataTable6.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					for (int i = 0; i < 13; i++)
					{
						if (!string.IsNullOrEmpty(dataRow["Class" + i].ToString()))
						{
							DataRow dataRow2 = dataTable.NewRow();
							dataRow2["Class"] = i;
							dataRow2["Weekday"] = dataRow["Weekday"];
							dataRow2["SubjectName"] = jc_Timetable.GetSubjectName(dataRow["Class" + i].ToString());
							dataTable5.DefaultView.RowFilter = string.Concat(new object[]
							{
								"GradeId='",
								dataRow["GradeID"],
								"'AND Weekday='",
								dataRow["Weekday"],
								"'AND Number=",
								i + 1
							});
							if (dataTable5.DefaultView.Count > 0)
							{
								DataRow dataRow3 = dataTable5.DefaultView.ToTable().Rows[0];
								dataRow2["UpTime"] = dataRow3["StartTime"];
								dataRow2["DnTime"] = dataRow3["EndTime"];
							}
							if (!string.IsNullOrEmpty(dataRow2["SubjectName"].ToString()))
							{
								DataRow dataRow4 = dataTable3.Rows.Find(dataRow["ClassID"].ToString());
								if (dataRow4 != null)
								{
									dataRow2["ClassName"] = dataRow4["ClassName"];
									dataRow2["IsMajor"] = true;
									dataTable.Rows.Add(dataRow2);
								}
							}
							else if (!string.IsNullOrEmpty(dataRow["Class" + i].ToString()))
							{
								DataRow dataRow5 = dataTable4.Rows.Find(new object[]
								{
									dataRow["ClassID"],
									dataRow["Class" + i]
								});
								if (dataRow5 != null)
								{
									DataRow dataRow6 = dataTable3.Rows.Find(dataRow5["ClassID"]);
									if (dataRow6 != null)
									{
										dataRow2["ClassName"] = dataRow6["ClassName"];
									}
									else if (dictionary.ContainsKey(dataRow5["ClassID"].ToString()))
									{
										dataRow2["ClassName"] = dictionary[dataRow5["ClassID"].ToString()];
									}
									else
									{
										dataRow2["ClassName"] = jc_ClassInfos.GetClassName(new Guid(dataRow5["ClassID"].ToString()));
										if (string.IsNullOrEmpty(dataRow2["ClassName"].ToString()))
										{
											goto IL_6EC;
										}
										dictionary.Add(dataRow5["ClassID"].ToString(), dataRow2["ClassName"].ToString());
									}
									DataRow dataRow7 = dataTable2.Rows.Find(dataRow["Class" + i]);
									if (dataRow7 != null)
									{
										dataRow2["SubjectName"] = dataRow7["DictText"];
										dataRow2["IsMajor"] = true;
										dataTable.Rows.Add(dataRow2);
									}
								}
							}
						}
						IL_6EC:;
					}
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendLine("SELECT JC_TeacherTimetable.*,JC_ClassInfos.GradeId FROM JC_TeacherTimetable ");
				stringBuilder2.AppendLine("INNER JOIN JC_ClassInfos ON ClassID=JC_ClassInfos.ID ");
				stringBuilder2.AppendFormat("WHERE TermID='{0}'AND JC_ClassInfos.TeacherNo='{1}'AND SubjectCode IN('0','CM','AMStudy')", TermID, TeacherNo);
				stringBuilder2.AppendLine("UNION ");
				stringBuilder2.AppendLine("SELECT a.*,JC_Subjects.GradeID FROM JC_TeacherTimetable a ");
				stringBuilder2.AppendLine("INNER JOIN JC_Subjects ON JC_Subjects.ClassID=a.ClassID AND StatusCode='1'AND JC_Subjects.TermID=a.TermID AND JC_Subjects.SubjectCode=a.SubjectCode ");
				stringBuilder2.AppendFormat("WHERE a.TermID='{0}'AND JC_Subjects.TeacherNo='{1}'", TermID, TeacherNo);
				DataTable dataTable7 = DbHelperSQL.Query(stringBuilder2.ToString(), null).Tables[0];
				foreach (object obj2 in dataTable7.Rows)
				{
					DataRow dataRow8 = (DataRow)obj2;
					if (dataTable.Select(string.Concat(new object[]
					{
						"IsMajor=1 AND Class=",
						dataRow8["Class"],
						" AND Weekday=",
						dataRow8["Weekday"]
					})).Length == 0)
					{
						DataRow dataRow2 = dataTable.NewRow();
						dataRow2["Class"] = dataRow8["Class"];
						dataRow2["Weekday"] = dataRow8["Weekday"];
						DataRow dataRow6 = dataTable3.Rows.Find(dataRow8["ClassID"].ToString());
						if (dataRow6 != null)
						{
							dataRow2["ClassName"] = dataRow6["ClassName"];
						}
						else if (dictionary.ContainsKey(dataRow8["ClassID"].ToString()))
						{
							dataRow2["ClassName"] = dictionary[dataRow8["ClassID"].ToString()];
						}
						else
						{
							dataRow2["ClassName"] = jc_ClassInfos.GetClassName(new Guid(dataRow8["ClassID"].ToString()));
							if (string.IsNullOrEmpty(dataRow2["ClassName"].ToString()))
							{
								continue;
							}
							dictionary.Add(dataRow8["ClassID"].ToString(), dataRow2["ClassName"].ToString());
						}
						dataTable5.DefaultView.RowFilter = string.Concat(new object[]
						{
							"GradeId='",
							dataRow8["GradeId"],
							"'AND Weekday='",
							dataRow8["Weekday"],
							"'AND Number=",
							dataRow8["Class"]
						});
						if (dataTable5.DefaultView.Count > 0)
						{
							DataRow dataRow3 = dataTable5.DefaultView.ToTable().Rows[0];
							dataRow2["UpTime"] = dataRow3["StartTime"];
							dataRow2["DnTime"] = dataRow3["EndTime"];
						}
						dataRow2["SubjectName"] = jc_Timetable.GetSubjectName(dataRow8["SubjectCode"].ToString());
						if (!string.IsNullOrEmpty(dataRow2["SubjectName"].ToString()))
						{
							dataRow2["IsMajor"] = false;
							dataTable.Rows.Add(dataRow2);
						}
						else
						{
							DataRow dataRow7 = dataTable2.Rows.Find(dataRow8["SubjectCode"].ToString());
							if (dataRow7 != null)
							{
								dataRow2["SubjectName"] = dataRow7["DictText"];
								dataRow2["IsMajor"] = false;
								dataTable.Rows.Add(dataRow2);
							}
						}
					}
				}
			}
			return dataTable;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0003596C File Offset: 0x00033B6C
		public DataTable GetAllTeacherTimetable(int ColumnId)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Class", typeof(int));
			dataTable.Columns.Add("ClassId", typeof(string));
			dataTable.Columns.Add("ClassName", typeof(string));
			dataTable.Columns.Add("TeacherNo", typeof(string));
			dataTable.Columns.Add("TeacherName", typeof(string));
			dataTable.Columns.Add("SubjectName", typeof(string));
			dataTable.Columns.Add("OverClassTime", typeof(string));
			dataTable.Columns.Add("BeginClassTime", typeof(string));
			dataTable.Columns.Add("IsMajor", typeof(bool));
			dataTable.PrimaryKey = new DataColumn[]
			{
				dataTable.Columns["ClassId"],
				dataTable.Columns["Class"],
				dataTable.Columns["IsMajor"]
			};
			DataTable dataTable2 = new JC_TermInfos().GetCurrentTerm(ColumnId.ToString()).Tables[0];
			if (dataTable2.Rows.Count > 0)
			{
				DateTime now = DateTime.Now;
				int num = (int)((now.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : now.DayOfWeek);
				DataTable dataTable3 = new JC_ClassInfos().GetList(string.Concat(new object[]
				{
					"SchoolYear='",
					dataTable2.Rows[0]["SchoolYear"],
					"'AND SchoolId=",
					dataTable2.Rows[0]["SchoolColumnId"]
				}), "ClassName,ID,GradeId,TeacherNo", "").Tables[0];
				dataTable3.PrimaryKey = new DataColumn[]
				{
					dataTable3.Columns["ID"]
				};
				DataTable dataTable4 = GetRecordByPageOrder.GetModel("UserInfos INNER JOIN JC_ClassInfos ON TeacherNo=UserNo AND SchoolId=ColumnId AND SchoolYear='" + dataTable2.Rows[0]["SchoolYear"] + "'", "DISTINCT TName,UserNo", "ColumnId=" + dataTable2.Rows[0]["SchoolColumnId"], null).Tables[0];
				dataTable4.PrimaryKey = new DataColumn[]
				{
					dataTable4.Columns["UserNo"]
				};
				DataTable dataTable5 = new JC_Subjects().GetList("TermID='" + dataTable2.Rows[0]["ID"] + "'AND StatusCode='1'").Tables[0];
				dataTable5.PrimaryKey = new DataColumn[]
				{
					dataTable5.Columns["ClassID"],
					dataTable5.Columns["SubjectCode"]
				};
				DataTable dataTable6 = GetRecordByPageOrder.GetModel("Site_Dictionary", "DictText,DictValue", "DictTypeId=28", null).Tables[0];
				dataTable6.PrimaryKey = new DataColumn[]
				{
					dataTable6.Columns["DictValue"]
				};
				DataTable dataTable7 = new JC_TimetableConfig().GetList(string.Concat(new object[]
				{
					"TermID='",
					dataTable2.Rows[0]["ID"],
					"'AND Weekday='",
					num,
					"'"
				})).Tables[0];
				dataTable7.PrimaryKey = new DataColumn[]
				{
					dataTable7.Columns["GradeId"],
					dataTable7.Columns["Number"]
				};
				JC_Timetable jc_Timetable = new JC_Timetable();
				DataTable dataTable8 = jc_Timetable.GetList(string.Concat(new object[]
				{
					"TermID='",
					dataTable2.Rows[0]["ID"],
					"'AND Weekday='",
					num,
					"'AND(ISNULL(Class0,'')!=''OR ISNULL(Class1,'')!=''OR ISNULL(Class2,'')!=''OR ISNULL(Class3,'')!=''OR ISNULL(Class4,'')!=''OR ISNULL(Class5,'')!=''OR ISNULL(Class6,'')!=''OR ISNULL(Class7,'')!=''OR ISNULL(Class8,'')!=''OR ISNULL(Class9,'')!=''OR ISNULL(Class10,'')!=''OR ISNULL(Class11,'')!=''OR ISNULL(Class12,'')!='')"
				})).Tables[0];
				foreach (object obj in dataTable8.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DataRow dataRow2 = dataTable3.Rows.Find(dataRow["ClassID"]);
					if (dataRow2 != null)
					{
						for (int i = 0; i < 13; i++)
						{
							if (!string.IsNullOrEmpty(dataRow["Class" + i].ToString()) && !(dataRow["Class" + i].ToString() == "AMStudy"))
							{
								DataRow dataRow3 = dataTable.NewRow();
								dataRow3["Class"] = i;
								dataRow3["ClassId"] = dataRow2["ID"];
								dataRow3["ClassName"] = dataRow2["ClassName"];
								DataRow dataRow4 = dataTable7.Rows.Find(new object[]
								{
									dataRow["GradeID"],
									i
								});
								if (dataRow4 != null)
								{
									dataRow3["BeginClassTime"] = dataRow4["StartTime"];
									dataRow3["OverClassTime"] = dataRow4["EndTime"];
									dataRow3["SubjectName"] = jc_Timetable.GetSubjectName(dataRow["Class" + i].ToString());
									if (!string.IsNullOrEmpty(dataRow3["SubjectName"].ToString()))
									{
										DataRow dataRow5 = dataTable4.Rows.Find(dataRow2["TeacherNo"].ToString());
										if (dataRow5 != null)
										{
											dataRow3["TeacherNo"] = dataRow5["UserNo"];
											dataRow3["TeacherName"] = dataRow5["TName"];
											dataRow3["IsMajor"] = true;
											dataTable.Rows.Add(dataRow3);
										}
									}
									else
									{
										DataRow dataRow6 = dataTable5.Rows.Find(new object[]
										{
											dataRow["ClassID"],
											dataRow["Class" + i]
										});
										if (dataRow6 != null)
										{
											dataRow3["TeacherNo"] = dataRow6["TeacherNo"];
											dataRow3["TeacherName"] = dataRow6["TName"];
											DataRow dataRow7 = dataTable6.Rows.Find(dataRow["Class" + i]);
											if (dataRow7 != null)
											{
												dataRow3["SubjectName"] = dataRow7["DictText"];
												dataRow3["IsMajor"] = true;
												dataTable.Rows.Add(dataRow3);
											}
										}
									}
								}
							}
						}
					}
				}
				DataTable dataTable9 = this.GetList(string.Concat(new object[]
				{
					"TermID='",
					dataTable2.Rows[0]["ID"],
					"'AND SubjectCode!='AMStudy' AND Weekday=",
					num
				})).Tables[0];
				foreach (object obj2 in dataTable9.Rows)
				{
					DataRow dataRow8 = (DataRow)obj2;
					DataRow dataRow2 = null;
					if (!dataTable.Rows.Contains(new object[]
					{
						dataRow8["ClassID"],
						dataRow8["Class"],
						true
					}) && (dataRow2 = dataTable3.Rows.Find(dataRow8["ClassID"])) != null)
					{
						DataRow dataRow3 = dataTable.NewRow();
						dataRow3["Class"] = dataRow8["Class"];
						dataRow3["ClassId"] = dataRow8["ClassID"];
						dataRow3["ClassName"] = dataRow2["ClassName"];
						DataRow dataRow4 = dataTable7.Rows.Find(new object[]
						{
							dataRow2["GradeId"],
							dataRow8["Class"]
						});
						if (dataRow4 != null)
						{
							dataRow3["BeginClassTime"] = dataRow4["StartTime"];
							dataRow3["OverClassTime"] = dataRow4["EndTime"];
							dataRow3["SubjectName"] = jc_Timetable.GetSubjectName(dataRow8["SubjectCode"].ToString());
							if (!string.IsNullOrEmpty(dataRow3["SubjectName"].ToString()))
							{
								DataRow dataRow5 = dataTable4.Rows.Find(dataRow2["TeacherNo"].ToString());
								if (dataRow5 != null)
								{
									dataRow3["TeacherNo"] = dataRow5["UserNo"];
									dataRow3["TeacherName"] = dataRow5["TName"];
									dataRow3["IsMajor"] = false;
									dataTable.Rows.Add(dataRow3);
								}
							}
							else
							{
								DataRow dataRow6 = dataTable5.Rows.Find(new object[]
								{
									dataRow8["ClassID"],
									dataRow8["SubjectCode"]
								});
								if (dataRow6 != null)
								{
									dataRow3["TeacherNo"] = dataRow6["TeacherNo"];
									dataRow3["TeacherName"] = dataRow6["TName"];
									DataRow dataRow7 = dataTable6.Rows.Find(dataRow8["SubjectCode"]);
									if (dataRow7 != null)
									{
										dataRow3["SubjectName"] = dataRow7["DictText"];
										dataRow3["IsMajor"] = false;
										dataTable.Rows.Add(dataRow3);
									}
								}
							}
						}
					}
				}
				dataTable.DefaultView.Sort = "Class,BeginClassTime";
				dataTable = dataTable.DefaultView.ToTable();
			}
			return dataTable;
		}
	}
}
