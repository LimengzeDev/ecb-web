using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200003D RID: 61
	public class JC_Timetable : IJC_Timetable
	{
		// Token: 0x06000351 RID: 849 RVA: 0x00039B0C File Offset: 0x00037D0C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Timetable_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00039B70 File Offset: 0x00037D70
		public bool Add(JC_Timetable model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_Timetable(");
			stringBuilder.Append("ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,Weekday,Class1,Class2,Class3,Class4,Class5,Class6,Class7,Class8,Class9,Class10,Class11,Class12,SchoolYear,Class0)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SchoolColumnID,@SchoolColumnPath,@GradeID,@ClassID,@TermID,@Weekday,@Class1,@Class2,@Class3,@Class4,@Class5,@Class6,@Class7,@Class8,@Class9,@Class10,@Class11,@Class12,@SchoolYear,@Class0)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class1", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class2", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class3", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class4", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class5", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class6", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class7", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class8", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class9", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class10", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class11", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class12", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class0", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeID;
			array[4].Value = model.ClassID;
			array[5].Value = model.TermID;
			array[6].Value = model.Weekday;
			array[7].Value = model.Class1;
			array[8].Value = model.Class2;
			array[9].Value = model.Class3;
			array[10].Value = model.Class4;
			array[11].Value = model.Class5;
			array[12].Value = model.Class6;
			array[13].Value = model.Class7;
			array[14].Value = model.Class8;
			array[15].Value = model.Class9;
			array[16].Value = model.Class10;
			array[17].Value = model.Class11;
			array[18].Value = model.Class12;
			array[19].Value = model.SchoolYear;
			array[20].Value = model.Class0;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00039ECC File Offset: 0x000380CC
		public bool Update(JC_Timetable model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_Timetable set ");
			stringBuilder.Append("SchoolColumnID=@SchoolColumnID,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("GradeID=@GradeID,");
			stringBuilder.Append("ClassID=@ClassID,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("Weekday=@Weekday,");
			stringBuilder.Append("Class1=@Class1,");
			stringBuilder.Append("Class2=@Class2,");
			stringBuilder.Append("Class3=@Class3,");
			stringBuilder.Append("Class4=@Class4,");
			stringBuilder.Append("Class5=@Class5,");
			stringBuilder.Append("Class6=@Class6,");
			stringBuilder.Append("Class7=@Class7,");
			stringBuilder.Append("Class8=@Class8,");
			stringBuilder.Append("Class9=@Class9,");
			stringBuilder.Append("Class10=@Class10,");
			stringBuilder.Append("Class11=@Class11,");
			stringBuilder.Append("Class12=@Class12,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("Class0=@Class0");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class1", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class2", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class3", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class4", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class5", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class6", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class7", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class8", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class9", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class10", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class11", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class12", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class0", SqlDbType.NVarChar, 10),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SchoolColumnID;
			array[1].Value = model.SchoolColumnPath;
			array[2].Value = model.GradeID;
			array[3].Value = model.ClassID;
			array[4].Value = model.TermID;
			array[5].Value = model.Weekday;
			array[6].Value = model.Class1;
			array[7].Value = model.Class2;
			array[8].Value = model.Class3;
			array[9].Value = model.Class4;
			array[10].Value = model.Class5;
			array[11].Value = model.Class6;
			array[12].Value = model.Class7;
			array[13].Value = model.Class8;
			array[14].Value = model.Class9;
			array[15].Value = model.Class10;
			array[16].Value = model.Class11;
			array[17].Value = model.Class12;
			array[18].Value = model.SchoolYear;
			array[19].Value = model.Class0;
			array[20].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0003A300 File Offset: 0x00038500
		public bool Delete(Guid TermID, Guid ClassID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TermID;
			array[1].Value = ClassID;
			DbHelperSQL.RunProcedure("UP_JC_Timetable_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0003A380 File Offset: 0x00038580
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Timetable ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0003A3DC File Offset: 0x000385DC
		public JC_Timetable GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select top 1 * from JC_Timetable ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_Timetable jc_Timetable = new JC_Timetable();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_Timetable result;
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

		// Token: 0x06000357 RID: 855 RVA: 0x0003A494 File Offset: 0x00038694
		public JC_Timetable DataRowToModel(DataRow row)
		{
			JC_Timetable jc_Timetable = new JC_Timetable();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_Timetable.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_Timetable.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_Timetable.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_Timetable.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_Timetable.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_Timetable.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["Weekday"] != null)
				{
					jc_Timetable.Weekday = row["Weekday"].ToString();
				}
				if (row["Class0"] != null)
				{
					jc_Timetable.Class0 = row["Class0"].ToString();
				}
				if (row["Class1"] != null)
				{
					jc_Timetable.Class1 = row["Class1"].ToString();
				}
				if (row["Class2"] != null)
				{
					jc_Timetable.Class2 = row["Class2"].ToString();
				}
				if (row["Class3"] != null)
				{
					jc_Timetable.Class3 = row["Class3"].ToString();
				}
				if (row["Class4"] != null)
				{
					jc_Timetable.Class4 = row["Class4"].ToString();
				}
				if (row["Class5"] != null)
				{
					jc_Timetable.Class5 = row["Class5"].ToString();
				}
				if (row["Class6"] != null)
				{
					jc_Timetable.Class6 = row["Class6"].ToString();
				}
				if (row["Class7"] != null)
				{
					jc_Timetable.Class7 = row["Class7"].ToString();
				}
				if (row["Class8"] != null)
				{
					jc_Timetable.Class8 = row["Class8"].ToString();
				}
				if (row["Class9"] != null)
				{
					jc_Timetable.Class9 = row["Class9"].ToString();
				}
				if (row["Class10"] != null)
				{
					jc_Timetable.Class10 = row["Class10"].ToString();
				}
				if (row["Class11"] != null)
				{
					jc_Timetable.Class11 = row["Class11"].ToString();
				}
				if (row["Class12"] != null)
				{
					jc_Timetable.Class12 = row["Class12"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_Timetable.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_Timetable;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0003A900 File Offset: 0x00038B00
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_Timetable ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0003A968 File Offset: 0x00038B68
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_Timetable ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0003AA14 File Offset: 0x00038C14
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Timetable ");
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

		// Token: 0x0600035B RID: 859 RVA: 0x0003AA88 File Offset: 0x00038C88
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
			stringBuilder.Append(")AS Row, T.*  from JC_Timetable T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0003AB4C File Offset: 0x00038D4C
		public DataSet GetTimetableInfos(string ClassID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = "#tempTimetable" + DateTime.Now.ToString("mmssfff");
			stringBuilder.Append("if object_id(N'#tempCourse',N'U') is not null drop table #tempCourse ");
			stringBuilder.Append("create table #tempCourse(CourseCode Nvarchar(10),CourseName Nvarchar(50)) ");
			stringBuilder.Append("insert into #tempCourse SELECT '0','自习' UNION ALL SELECT 'CM','班会' UNION ALL SELECT 'AMStudy','早自习'");
			stringBuilder.Append("insert into #tempCourse SELECT DictValue,DictText from Site_Dictionary where DictTypeId=28 ");
			stringBuilder.Append("SELECT Weekday 星期,(CASE WHEN Class0=CourseCode THEN'0,'ELSE''END+CASE WHEN Class1=CourseCode THEN'1,'ELSE''END+CASE WHEN Class2=CourseCode THEN'2,'ELSE''END+CASE WHEN Class3=CourseCode THEN'3,'ELSE''END+CASE WHEN Class4=CourseCode THEN'4,'ELSE''END+CASE WHEN Class5=CourseCode THEN'5,'ELSE''END+CASE WHEN Class6=CourseCode THEN'6,'ELSE''END+CASE WHEN Class7=CourseCode THEN'7,'ELSE''END+CASE WHEN Class8=CourseCode THEN'8,'ELSE''END+CASE WHEN Class9=CourseCode THEN'9,'ELSE''END+CASE WHEN Class10=CourseCode THEN'10,'ELSE''END+CASE WHEN Class11=CourseCode THEN'11,'ELSE''END+CASE WHEN Class12=CourseCode THEN'12,'ELSE''END)节次,CourseName 科目 into " + text + " FROM JC_Timetable ");
			stringBuilder.Append("INNER join #tempCourse on ClassID='" + ClassID + "' ");
			stringBuilder.Append("inner join JC_TermInfos on JC_TermInfos.ID=JC_Timetable.TermID AND IsCurrentTerm=1 ");
			stringBuilder.Append("drop table #tempCourse ");
			stringBuilder.Append("select * from " + text + " where 节次 != '' drop table " + text);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0003AC1C File Offset: 0x00038E1C
		public DataTable GetTimetable(Guid ClassID, Guid TermID)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Class", typeof(int));
			dataTable.Columns.Add("Weekday", typeof(int));
			dataTable.Columns.Add("SubjectName", typeof(string));
			dataTable.Columns.Add("Mark", typeof(string));
			DataTable dataTable2 = GetRecordByPageOrder.GetModel("Site_Dictionary", "DictText,DictValue", "DictTypeId=28", null).Tables[0];
			dataTable2.PrimaryKey = new DataColumn[]
			{
				dataTable2.Columns["DictValue"]
			};
			DataTable dataTable3 = this.GetList(string.Concat(new object[]
			{
				"ClassID='",
				ClassID,
				"'AND TermID='",
				TermID,
				"'"
			})).Tables[0];
			foreach (object obj in dataTable3.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				for (int i = 0; i < 13; i++)
				{
					if (!string.IsNullOrEmpty(dataRow["Class" + i].ToString()))
					{
						DataRow dataRow2 = dataTable.NewRow();
						DataRow dataRow3 = dataTable2.Rows.Find(dataRow["Class" + i]);
						dataRow2["SubjectName"] = ((dataRow3 != null) ? dataRow3["DictText"] : this.GetSubjectName(dataRow["Class" + i].ToString()));
						if (!string.IsNullOrEmpty(dataRow2["SubjectName"].ToString()))
						{
							dataRow2["Class"] = i;
							dataRow2["Weekday"] = int.Parse(dataRow["Weekday"].ToString());
							dataRow2["Mark"] = "timetable";
							dataTable.Rows.Add(dataRow2);
						}
					}
				}
			}
			DataTable dataTable4 = new JC_TeacherTimetable().GetList(string.Concat(new object[]
			{
				"ClassID='",
				ClassID,
				"'AND TermID='",
				TermID,
				"'"
			})).Tables[0];
			foreach (object obj2 in dataTable4.Rows)
			{
				DataRow dataRow4 = (DataRow)obj2;
				if (dataTable.Select(string.Concat(new object[]
				{
					"Mark='timetable' AND Class=",
					dataRow4["Class"],
					" AND Weekday=",
					dataRow4["Weekday"]
				})).Length == 0)
				{
					DataRow dataRow2 = dataTable.NewRow();
					DataRow dataRow3 = dataTable2.Rows.Find(dataRow4["SubjectCode"]);
					dataRow2["SubjectName"] = ((dataRow3 != null) ? dataRow3["DictText"] : this.GetSubjectName(dataRow4["SubjectCode"].ToString()));
					if (!string.IsNullOrEmpty(dataRow2["SubjectName"].ToString()))
					{
						dataRow2["Class"] = dataRow4["Class"];
						dataRow2["Weekday"] = dataRow4["Weekday"];
						dataRow2["Mark"] = "teacherTimetable";
						dataTable.Rows.Add(dataRow2);
					}
				}
			}
			return dataTable;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0003B0C0 File Offset: 0x000392C0
		public DataTable GetTimetableByStudent(Guid StudentId, Guid TermID)
		{
			DataTable dataTable = new DataTable();
			JC_StudentInfos model = new JC_StudentInfos().GetModel(StudentId);
			if (model != null)
			{
				JC_ElectiveCourses jc_ElectiveCourses = new JC_ElectiveCourses();
				JC_ElectiveCourses jc_ElectiveCourses2 = new JC_ElectiveCourses();
				dataTable = this.GetTimetable(model.ClassID, TermID);
				DataTable dataTable2 = new JC_UserTimeTable().GetList(string.Concat(new object[]
				{
					"UserID='",
					StudentId,
					"'AND TermID='",
					TermID,
					"'"
				})).Tables[0];
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					for (int i = 1; i <= 12; i++)
					{
						if (dataTable.Select(string.Concat(new object[]
						{
							"Weekday=",
							dataRow["Weekday"],
							" AND Class=",
							i
						})).Length == 0 && !string.IsNullOrEmpty(dataRow["Class" + i].ToString()) && (jc_ElectiveCourses = jc_ElectiveCourses2.GetModel(new Guid(dataRow["Class" + i].ToString()))) != null)
						{
							DataRow dataRow2 = dataTable.NewRow();
							dataRow2["Class"] = i;
							dataRow2["Weekday"] = dataRow["Weekday"];
							dataRow2["SubjectName"] = jc_ElectiveCourses.CourseName;
							dataRow2["Mark"] = "userTimetable";
							dataTable.Rows.Add(dataRow2);
						}
					}
				}
			}
			return dataTable;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0003B304 File Offset: 0x00039504
		public string GetSubjectName(string SubjectCode)
		{
			string result = "";
			if (SubjectCode != null)
			{
				if (!(SubjectCode == "0"))
				{
					if (!(SubjectCode == "CM"))
					{
						if (SubjectCode == "AMStudy")
						{
							result = "早自习";
						}
					}
					else
					{
						result = "班会";
					}
				}
				else
				{
					result = "自习";
				}
			}
			return result;
		}
	}
}
