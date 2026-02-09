using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000057 RID: 87
	public class JC_Subjects
	{
		// Token: 0x060005D3 RID: 1491 RVA: 0x00058850 File Offset: 0x00056A50
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Subjects_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x000588B4 File Offset: 0x00056AB4
		public bool Add(JC_Subjects model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TName", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			Guid guid = Guid.NewGuid();
			array[0].Value = guid;
			array[1].Value = model.TeacherNo;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.TermID;
			array[5].Value = model.GradeID;
			array[6].Value = model.ClassID;
			array[7].Value = model.SubjectCode;
			array[8].Value = model.StatusCode;
			array[9].Value = model.CreateDate;
			array[10].Value = model.LastEditDate;
			array[11].Value = model.LastEditBy;
			array[12].Value = model.TName;
			array[13].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Subjects_ADD", array, out num, null);
			bool result;
			if (num > 0)
			{
				model.ID = guid;
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00058AF8 File Offset: 0x00056CF8
		public bool Update(JC_Subjects model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StatusCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TName", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.TeacherNo;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.TermID;
			array[5].Value = model.GradeID;
			array[6].Value = model.ClassID;
			array[7].Value = model.SubjectCode;
			array[8].Value = model.StatusCode;
			array[9].Value = model.CreateDate;
			array[10].Value = model.LastEditDate;
			array[11].Value = model.LastEditBy;
			array[12].Value = model.TName;
			array[13].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_Subjects_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00058D24 File Offset: 0x00056F24
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_Subjects_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00058D84 File Offset: 0x00056F84
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Subjects ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00058DE0 File Offset: 0x00056FE0
		public JC_Subjects GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_Subjects jc_Subjects = new JC_Subjects();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Subjects_GetModel", array, "ds", null);
			JC_Subjects result;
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

		// Token: 0x060005D9 RID: 1497 RVA: 0x00058E7C File Offset: 0x0005707C
		public JC_Subjects DataRowToModel(DataRow row)
		{
			JC_Subjects jc_Subjects = new JC_Subjects();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_Subjects.ID = new Guid(row["ID"].ToString());
				}
				if (row["TeacherNo"] != null)
				{
					jc_Subjects.TeacherNo = row["TeacherNo"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_Subjects.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_Subjects.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_Subjects.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_Subjects.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_Subjects.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					jc_Subjects.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["StatusCode"] != null)
				{
					jc_Subjects.StatusCode = row["StatusCode"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_Subjects.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_Subjects.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_Subjects.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["TName"] != null)
				{
					jc_Subjects.TName = row["TName"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_Subjects.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_Subjects;
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00059234 File Offset: 0x00057434
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,TeacherNo,ColumnId,ColumnPath,TermID,GradeID,ClassID,SubjectCode,StatusCode,CreateDate,LastEditDate,LastEditBy,TName,SchoolYear ");
			stringBuilder.Append(" FROM JC_Subjects ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0005929C File Offset: 0x0005749C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,TeacherNo,ColumnId,ColumnPath,TermID,GradeID,ClassID,SubjectCode,StatusCode,CreateDate,LastEditDate,LastEditBy,TName,SchoolYear ");
			stringBuilder.Append(" FROM JC_Subjects ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00059348 File Offset: 0x00057548
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Subjects ");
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

		// Token: 0x060005DD RID: 1501 RVA: 0x000593BC File Offset: 0x000575BC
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
			stringBuilder.Append(")AS Row, T.*  from JC_Subjects T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00059480 File Offset: 0x00057680
		public bool DeleteByClassID(Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Subjects ");
			stringBuilder.Append(" where ClassID = '" + ClassId + "'  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x000594E0 File Offset: 0x000576E0
		public DataSet GetSubjectByClassTeacherNo(string ClassID, string TeacherNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct b.DictText,b.DictValue ");
			stringBuilder.Append("from JC_Subjects a left join Site_Dictionary b on a.SubjectCode=b.DictValue and b.DictTypeId=28 ");
			stringBuilder.Append(string.Format("where TeacherNo='{0}' and ClassID='{1}'", TeacherNo, ClassID));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00059530 File Offset: 0x00057730
		public DataSet GetTeachSubjects(int columnId, string teacherNo, string gradeId = "")
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = columnId;
			array[1].Value = teacherNo;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @SchoolYear nvarchar(10)");
			stringBuilder.AppendLine("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1 ");
			stringBuilder.AppendLine("select distinct a.SubjectCode,b.DictText SubjectName from JC_Subjects a ");
			stringBuilder.Append("inner join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ");
			stringBuilder.Append("where a.StatusCode='1'and a.SchoolYear=@SchoolYear and a.TeacherNo=@TeacherNo and a.ColumnId=@ColumnId");
			Guid guid;
			bool flag = !string.IsNullOrEmpty(gradeId) && Guid.TryParse(gradeId, out guid);
			if (flag)
			{
				stringBuilder.Append(" and a.GradeID='" + gradeId + "'");
			}
			stringBuilder.Append(" order by a.SubjectCode ");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00059624 File Offset: 0x00057824
		public DataSet GetTeachGrade(int columnId, string teacherNo)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = columnId;
			array[1].Value = teacherNo;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @SchoolYear nvarchar(10)");
			stringBuilder.AppendLine("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1 ");
			stringBuilder.Append("select distinct GradeId as ID,b.GradeName from JC_Subjects a inner join JC_GradeInfos b on a.GradeID=b.ID where a.StatusCode='1'and b.SchoolYear=@SchoolYear and a.TeacherNo=@TeacherNo and b.SchoolColumnId=@ColumnId");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x000596B8 File Offset: 0x000578B8
		public DataSet GetGradeByTeacher(int columnId, string teacherNo)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = columnId;
			array[1].Value = teacherNo;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @SchoolYear nvarchar(10)");
			stringBuilder.AppendLine("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1 ");
			stringBuilder.Append("select ID,GradeName,GradeCode from JC_GradeInfos WHERE ID IN (SELECT GradeID FROM JC_Subjects a WHERE a.StatusCode='1'and a.SchoolYear=@SchoolYear and a.TeacherNo=@TeacherNo and a.ColumnId=@ColumnId)OR ID IN(SELECT GradeId FROM dbo.JC_ClassInfos WHERE SchoolYear=@SchoolYear and TeacherNo=@TeacherNo and SchoolId=@ColumnId) order by OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0005974C File Offset: 0x0005794C
		public DataSet GetTeachClass(int columnId, string teacherNo, string gradeId = "")
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = columnId;
			array[1].Value = teacherNo;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @SchoolYear nvarchar(10)");
			stringBuilder.AppendLine("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1 ");
			stringBuilder.AppendLine("select distinct a.ClassID ID,c.ClassName,b.OrderId GradeOrder,c.OrderId ClassOrder,c.TeacherNo,c.PlaceId from JC_Subjects a ");
			stringBuilder.Append("inner join JC_GradeInfos b on a.GradeID=b.ID ");
			stringBuilder.Append("inner join JC_ClassInfos c on a.ClassID=c.ID ");
			stringBuilder.Append("where a.StatusCode='1'and b.SchoolYear=@SchoolYear and a.TeacherNo=@TeacherNo and b.SchoolColumnId=@ColumnId");
			Guid guid;
			bool flag = !string.IsNullOrEmpty(gradeId) && Guid.TryParse(gradeId, out guid);
			if (flag)
			{
				stringBuilder.Append(" and b.ID='" + gradeId + "'");
			}
			stringBuilder.AppendLine(" union ");
			stringBuilder.AppendLine("select a.ID,ClassName,b.OrderId GradeOrder,a.OrderId ClassOrder,a.TeacherNo,a.PlaceId from JC_ClassInfos a inner join JC_GradeInfos b on a.GradeId=b.ID ");
			stringBuilder.Append(" where a.TeacherNo=@TeacherNo and SchoolId=@ColumnId and b.SchoolYear=@SchoolYear ");
			if (flag)
			{
				stringBuilder.Append(" and b.ID='" + gradeId + "'");
			}
			stringBuilder.Append(" order by GradeOrder,ClassOrder ");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00059890 File Offset: 0x00057A90
		public string GetTeachClassIds(int columnId, string teacherNo, string gradeId = "")
		{
			List<string> list = new List<string>();
			DataSet teachClass = this.GetTeachClass(columnId, teacherNo, gradeId);
			if (teachClass != null && teachClass.Tables.Count > 0 && teachClass.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teachClass.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add("'" + dataRow["ID"].ToString() + "'");
				}
			}
			string result;
			if (list.Count > 0)
			{
				result = string.Join(",", list);
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x000599A0 File Offset: 0x00057BA0
		public string GetTeachClassIdsNoSingle(int columnId, string teacherNo, string gradeId = "")
		{
			List<string> list = new List<string>();
			DataSet teachClass = this.GetTeachClass(columnId, teacherNo, gradeId);
			if (teachClass != null && teachClass.Tables.Count > 0 && teachClass.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teachClass.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(dataRow["ID"].ToString() ?? "");
				}
			}
			string result;
			if (list.Count > 0)
			{
				result = string.Join(",", list);
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00059AAC File Offset: 0x00057CAC
		public DataSet GetSubjects(Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("select a.SubjectCode,a.TeacherNo,b.DictText SubjectName from JC_Subjects a left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue where a.ClassID='{0}'", classId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00059AE4 File Offset: 0x00057CE4
		public DataSet GetSubjects(int columnId, Guid gradeId, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,b.DictText StatusText,c.DictText SubjectName, m.MobilePhone,m.Photo,m.UserId from JC_Subjects a ");
			stringBuilder.Append(" left join Site_Dictionary b on b.DictTypeId=41 and a.StatusCode=b.DictValue ");
			stringBuilder.Append(" left join Site_Dictionary c on c.DictTypeId=28 and a.SubjectCode=c.DictValue  LEFT JOIN aspnet_Membership m ON a.TeacherNo = m.TeacherNo ");
			stringBuilder.AppendFormat(" where a.ColumnId={0} and a.GradeID='{1}' and a.ClassID='{2}' and a.StatusCode='1' order by CONVERT(int, a.SubjectCode)", columnId, gradeId, classId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00059B4C File Offset: 0x00057D4C
		public DataSet GetTeachGrade(int columnId, string teacherNo, string schoolYear)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = columnId;
			array[1].Value = teacherNo;
			array[2].Value = schoolYear;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select distinct GradeId as ID,b.GradeName,b.OrderId from JC_Subjects a ");
			stringBuilder.AppendLine("inner join JC_GradeInfos b on a.GradeID=b.ID and b.SchoolYear=@SchoolYear ");
			stringBuilder.AppendLine("where a.StatusCode='1' and a.TeacherNo=@TeacherNo and b.SchoolColumnId=@ColumnId ");
			stringBuilder.AppendLine("UNION ");
			stringBuilder.AppendLine("select b.ID,b.GradeName,b.OrderId from JC_ClassInfos a  ");
			stringBuilder.AppendLine("inner join JC_GradeInfos b on a.GradeId=b.ID and b.SchoolYear=@SchoolYear ");
			stringBuilder.AppendLine("where a.TeacherNo=@TeacherNo and SchoolId=@ColumnId ");
			stringBuilder.AppendLine("ORDER BY b.OrderId,GradeName desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00059C38 File Offset: 0x00057E38
		public DataSet GetTeacherID(Guid ClassId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ClassId;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT DISTINCT b.UserId,a.* FROM JC_Subjects a LEFT JOIN aspnet_Membership b ON a.TeacherNo = b.TeacherNo");
			stringBuilder.AppendLine(" where a.ClassID=@ClassId AND StatusCode = 1 ");
			stringBuilder.AppendLine("ORDER BY a.TeacherNo");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00059CB0 File Offset: 0x00057EB0
		public List<string> getTeacherIdsbyClassId(Guid ClassId)
		{
			List<string> list = new List<string>();
			DataSet teacherID = this.GetTeacherID(ClassId);
			if (teacherID != null && teacherID.Tables.Count > 0 && teacherID.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teacherID.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["UserId"].ToString() != "")
					{
						list.Add(dataRow["UserId"].ToString().ToLower() ?? "");
					}
				}
			}
			List<string> result;
			if (list.Count > 0)
			{
				HashSet<string> collection = new HashSet<string>(list);
				list.Clear();
				list.AddRange(collection);
				result = list;
			}
			else
			{
				result = new List<string>();
			}
			return result;
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00059DF4 File Offset: 0x00057FF4
		public DataSet GetTeachGradeWithStudentName(int columnId, string teacherNo, string name)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@StudentName", SqlDbType.NVarChar, 18)
			};
			array[0].Value = columnId;
			array[1].Value = teacherNo;
			array[2].Value = name;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @SchoolYear nvarchar(10)");
			stringBuilder.AppendLine("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1 ");
			stringBuilder.Append("select distinct GradeId as ID,b.GradeName,b.OrderId from JC_Subjects a inner join JC_GradeInfos b on a.GradeID=b.ID where a.StatusCode='1'and b.SchoolYear=@SchoolYear and a.TeacherNo=@TeacherNo and b.SchoolColumnId=@ColumnId ");
			if (name.Trim() != "")
			{
				stringBuilder.Append(" and b.ID IN(SELECT GradeId FROM dbo.JC_ClassInfos WHERE  ID in(select distinct ClassID from JC_StudentInfos where  charindex(@StudentName,StudentName)>0 )) ");
			}
			stringBuilder.AppendLine(" ORDER BY b.OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
