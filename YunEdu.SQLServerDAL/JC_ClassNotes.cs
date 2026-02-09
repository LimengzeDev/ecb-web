using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200000D RID: 13
	public class JC_ClassNotes : IJC_ClassNotes
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x0000BC08 File Offset: 0x00009E08
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_ClassNotes_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000BC6C File Offset: 0x00009E6C
		public bool Add(JC_ClassNotes model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NoteTitle", SqlDbType.NVarChar, 255),
				new SqlParameter("@NoteContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@NoteDate", SqlDbType.DateTime),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsNoteTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@IsSmsNote", SqlDbType.Bit, 1),
				new SqlParameter("@IsInnerNote", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeID;
			array[4].Value = model.ClassID;
			array[5].Value = model.TermID;
			array[6].Value = model.NoteTitle;
			array[7].Value = model.NoteContent;
			array[8].Value = model.NoteDate;
			array[9].Value = model.UserID;
			array[10].Value = model.IsNoteTeacher;
			array[11].Value = model.IsSmsNote;
			array[12].Value = model.IsInnerNote;
			array[13].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_ClassNotes_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000BEA0 File Offset: 0x0000A0A0
		public bool Update(JC_ClassNotes model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NoteTitle", SqlDbType.NVarChar, 255),
				new SqlParameter("@NoteContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@NoteDate", SqlDbType.DateTime),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsNoteTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@IsSmsNote", SqlDbType.Bit, 1),
				new SqlParameter("@IsInnerNote", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeID;
			array[4].Value = model.ClassID;
			array[5].Value = model.TermID;
			array[6].Value = model.NoteTitle;
			array[7].Value = model.NoteContent;
			array[8].Value = model.NoteDate;
			array[9].Value = model.UserID;
			array[10].Value = model.IsNoteTeacher;
			array[11].Value = model.IsSmsNote;
			array[12].Value = model.IsInnerNote;
			array[13].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_ClassNotes_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000C0D4 File Offset: 0x0000A2D4
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_ClassNotes_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000C134 File Offset: 0x0000A334
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_ClassNotes ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000C190 File Offset: 0x0000A390
		public JC_ClassNotes GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_ClassNotes jc_ClassNotes = new JC_ClassNotes();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_ClassNotes_GetModel", array, "ds", null);
			JC_ClassNotes result;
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

		// Token: 0x060000AD RID: 173 RVA: 0x0000C22C File Offset: 0x0000A42C
		public JC_ClassNotes DataRowToModel(DataRow row)
		{
			JC_ClassNotes jc_ClassNotes = new JC_ClassNotes();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_ClassNotes.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_ClassNotes.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_ClassNotes.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_ClassNotes.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_ClassNotes.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_ClassNotes.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["NoteTitle"] != null)
				{
					jc_ClassNotes.NoteTitle = row["NoteTitle"].ToString();
				}
				if (row["NoteContent"] != null)
				{
					jc_ClassNotes.NoteContent = row["NoteContent"].ToString();
				}
				if (row["NoteDate"] != null && row["NoteDate"].ToString() != "")
				{
					jc_ClassNotes.NoteDate = new DateTime?(DateTime.Parse(row["NoteDate"].ToString()));
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					jc_ClassNotes.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["IsNoteTeacher"] != null && row["IsNoteTeacher"].ToString() != "")
				{
					if (row["IsNoteTeacher"].ToString() == "1" || row["IsNoteTeacher"].ToString().ToLower() == "true")
					{
						jc_ClassNotes.IsNoteTeacher = true;
					}
					else
					{
						jc_ClassNotes.IsNoteTeacher = false;
					}
				}
				if (row["IsSmsNote"] != null && row["IsSmsNote"].ToString() != "")
				{
					if (row["IsSmsNote"].ToString() == "1" || row["IsSmsNote"].ToString().ToLower() == "true")
					{
						jc_ClassNotes.IsSmsNote = true;
					}
					else
					{
						jc_ClassNotes.IsSmsNote = false;
					}
				}
				if (row["IsInnerNote"] != null && row["IsInnerNote"].ToString() != "")
				{
					if (row["IsInnerNote"].ToString() == "1" || row["IsInnerNote"].ToString().ToLower() == "true")
					{
						jc_ClassNotes.IsInnerNote = true;
					}
					else
					{
						jc_ClassNotes.IsInnerNote = false;
					}
				}
				if (row["SchoolYear"] != null)
				{
					jc_ClassNotes.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_ClassNotes;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000C6E8 File Offset: 0x0000A8E8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,NoteTitle,NoteContent,NoteDate,UserID,IsNoteTeacher,IsSmsNote,IsInnerNote,SchoolYear ");
			stringBuilder.Append(" FROM JC_ClassNotes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000C750 File Offset: 0x0000A950
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,GradeID,ClassID,TermID,NoteTitle,NoteContent,NoteDate,UserID,IsNoteTeacher,IsSmsNote,IsInnerNote,SchoolYear ");
			stringBuilder.Append(" FROM JC_ClassNotes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000C7FC File Offset: 0x0000A9FC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_ClassNotes ");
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

		// Token: 0x060000B1 RID: 177 RVA: 0x0000C870 File Offset: 0x0000AA70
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
			stringBuilder.Append(")AS Row, T.*  from JC_ClassNotes T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000C934 File Offset: 0x0000AB34
		public DataSet GetDetailInfo(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.AreaName,c.TermName,d.GradeName,e.ClassName,a.UserID,a.NoteTitle,Convert(varchar(30),a.NoteDate,20) NoteDate,a.NoteContent from");
			stringBuilder.Append(" JC_ClassNotes a left join BM_Areas b on a.SchoolColumnID=b.ColumnID");
			stringBuilder.Append(" left join JC_TermInfos c on a.TermID=c.ID");
			stringBuilder.Append(" left join JC_GradeInfos d on a.GradeID=d.ID");
			stringBuilder.Append(" left join JC_ClassInfos e on a.ClassID=e.ID");
			stringBuilder.Append(" where a.ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
