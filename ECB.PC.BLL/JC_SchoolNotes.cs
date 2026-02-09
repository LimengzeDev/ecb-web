using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200004A RID: 74
	public class JC_SchoolNotes
	{
		// Token: 0x060003F0 RID: 1008 RVA: 0x00038608 File Offset: 0x00036808
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_SchoolNotes");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0003866C File Offset: 0x0003686C
		public bool Add(JC_SchoolNotes model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_SchoolNotes(");
			stringBuilder.Append("ID,SchoolColumnID,SchoolColumnPath,NoteTitle,NoteContent,NoteDate,UserID,NoteType,IsRemind,IsEnabled,SendType,SchoolYear,TermID,Attachment,SendArea,Creator,Ids)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SchoolColumnID,@SchoolColumnPath,@NoteTitle,@NoteContent,@NoteDate,@UserID,@NoteType,@IsRemind,@IsEnabled,@SendType,@SchoolYear,@TermID,@Attachment,@SendArea,@Creator,@Ids)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@NoteTitle", SqlDbType.NVarChar, 255),
				new SqlParameter("@NoteContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@NoteDate", SqlDbType.DateTime),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NoteType", SqlDbType.Int, 4),
				new SqlParameter("@IsRemind", SqlDbType.Bit, 1),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@SendType", SqlDbType.Int, 4),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Attachment", SqlDbType.NVarChar, -1),
				new SqlParameter("@SendArea", SqlDbType.NVarChar, 50),
				new SqlParameter("@Creator", SqlDbType.NVarChar, 50),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.NoteTitle;
			array[4].Value = model.NoteContent;
			array[5].Value = model.NoteDate;
			array[6].Value = model.UserID;
			array[7].Value = model.NoteType;
			array[8].Value = model.IsRemind;
			array[9].Value = model.IsEnabled;
			array[10].Value = model.SendType;
			array[11].Value = model.SchoolYear;
			array[12].Value = model.TermID;
			array[13].Value = model.Attachment;
			array[14].Value = model.SendArea;
			array[15].Value = model.Creator;
			array[16].Value = model.Ids;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0003892C File Offset: 0x00036B2C
		public bool Update(JC_SchoolNotes model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_SchoolNotes set ");
			stringBuilder.Append("SchoolColumnID=@SchoolColumnID,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("NoteTitle=@NoteTitle,");
			stringBuilder.Append("NoteContent=@NoteContent,");
			stringBuilder.Append("NoteDate=@NoteDate,");
			stringBuilder.Append("UserID=@UserID,");
			stringBuilder.Append("NoteType=@NoteType,");
			stringBuilder.Append("IsRemind=@IsRemind,");
			stringBuilder.Append("IsEnabled=@IsEnabled,");
			stringBuilder.Append("SendType=@SendType,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("TermID=@TermID,");
			stringBuilder.Append("Attachment=@Attachment,");
			stringBuilder.Append("SendArea=@SendArea,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("Ids=@Ids");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@NoteTitle", SqlDbType.NVarChar, 255),
				new SqlParameter("@NoteContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@NoteDate", SqlDbType.DateTime),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NoteType", SqlDbType.Int, 4),
				new SqlParameter("@IsRemind", SqlDbType.Bit, 1),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@SendType", SqlDbType.Int, 4),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Attachment", SqlDbType.NVarChar, -1),
				new SqlParameter("@SendArea", SqlDbType.NVarChar, 50),
				new SqlParameter("@Creator", SqlDbType.NVarChar, 50),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SchoolColumnID;
			array[1].Value = model.SchoolColumnPath;
			array[2].Value = model.NoteTitle;
			array[3].Value = model.NoteContent;
			array[4].Value = model.NoteDate;
			array[5].Value = model.UserID;
			array[6].Value = model.NoteType;
			array[7].Value = model.IsRemind;
			array[8].Value = model.IsEnabled;
			array[9].Value = model.SendType;
			array[10].Value = model.SchoolYear;
			array[11].Value = model.TermID;
			array[12].Value = model.Attachment;
			array[13].Value = model.SendArea;
			array[14].Value = model.Creator;
			array[15].Value = model.Ids;
			array[16].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00038C94 File Offset: 0x00036E94
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			string storedProcName = "UP_JC_SchoolNotes_Delete";
			IDataParameter[] parameters = array;
			DbHelperSQL.RunProcedure(storedProcName, parameters, out num, null);
			return num > 0;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00038CF4 File Offset: 0x00036EF4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_SchoolNotes ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00038D4C File Offset: 0x00036F4C
		public JC_SchoolNotes GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SchoolColumnID,SchoolColumnPath,NoteTitle,NoteContent,NoteDate,UserID,NoteType,IsRemind,IsEnabled,SendType,SchoolYear,TermID,Attachment,SendArea,Creator,Ids from JC_SchoolNotes ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_SchoolNotes jc_SchoolNotes = new JC_SchoolNotes();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_SchoolNotes result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00038DFC File Offset: 0x00036FFC
		public JC_SchoolNotes DataRowToModel(DataRow row)
		{
			JC_SchoolNotes jc_SchoolNotes = new JC_SchoolNotes();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					jc_SchoolNotes.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "";
				if (flag3)
				{
					jc_SchoolNotes.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				bool flag4 = row["SchoolColumnPath"] != null;
				if (flag4)
				{
					jc_SchoolNotes.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				bool flag5 = row["NoteTitle"] != null;
				if (flag5)
				{
					jc_SchoolNotes.NoteTitle = row["NoteTitle"].ToString();
				}
				bool flag6 = row["NoteContent"] != null;
				if (flag6)
				{
					jc_SchoolNotes.NoteContent = row["NoteContent"].ToString();
				}
				bool flag7 = row["NoteDate"] != null && row["NoteDate"].ToString() != "";
				if (flag7)
				{
					jc_SchoolNotes.NoteDate = new DateTime?(DateTime.Parse(row["NoteDate"].ToString()));
				}
				bool flag8 = row["UserID"] != null && row["UserID"].ToString() != "";
				if (flag8)
				{
					jc_SchoolNotes.UserID = new Guid(row["UserID"].ToString());
				}
				bool flag9 = row["NoteType"] != null && row["NoteType"].ToString() != "";
				if (flag9)
				{
					jc_SchoolNotes.NoteType = new int?(int.Parse(row["NoteType"].ToString()));
				}
				bool flag10 = row["IsRemind"] != null && row["IsRemind"].ToString() != "";
				if (flag10)
				{
					bool flag11 = row["IsRemind"].ToString() == "1" || row["IsRemind"].ToString().ToLower() == "true";
					if (flag11)
					{
						jc_SchoolNotes.IsRemind = true;
					}
					else
					{
						jc_SchoolNotes.IsRemind = false;
					}
				}
				bool flag12 = row["IsEnabled"] != null && row["IsEnabled"].ToString() != "";
				if (flag12)
				{
					bool flag13 = row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true";
					if (flag13)
					{
						jc_SchoolNotes.IsEnabled = true;
					}
					else
					{
						jc_SchoolNotes.IsEnabled = false;
					}
				}
				bool flag14 = row["SendType"] != null && row["SendType"].ToString() != "";
				if (flag14)
				{
					jc_SchoolNotes.SendType = new int?(int.Parse(row["SendType"].ToString()));
				}
				bool flag15 = row["SchoolYear"] != null;
				if (flag15)
				{
					jc_SchoolNotes.SchoolYear = row["SchoolYear"].ToString();
				}
				bool flag16 = row["TermID"] != null && row["TermID"].ToString() != "";
				if (flag16)
				{
					jc_SchoolNotes.TermID = new Guid(row["TermID"].ToString());
				}
				bool flag17 = row["Attachment"] != null;
				if (flag17)
				{
					jc_SchoolNotes.Attachment = row["Attachment"].ToString();
				}
				bool flag18 = row["SendArea"] != null;
				if (flag18)
				{
					jc_SchoolNotes.SendArea = row["SendArea"].ToString();
				}
				bool flag19 = row["Creator"] != null;
				if (flag19)
				{
					jc_SchoolNotes.Creator = row["Creator"].ToString();
				}
				bool flag20 = row["Ids"] != null;
				if (flag20)
				{
					jc_SchoolNotes.Ids = row["Ids"].ToString();
				}
			}
			return jc_SchoolNotes;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000392D8 File Offset: 0x000374D8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,NoteTitle,NoteContent,NoteDate,UserID,NoteType,IsRemind,IsEnabled,SendType,SchoolYear,TermID,Attachment,SendArea,Creator,Ids ");
			stringBuilder.Append(" FROM JC_SchoolNotes ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0003933C File Offset: 0x0003753C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,NoteTitle,NoteContent,NoteDate,UserID,NoteType,IsRemind,IsEnabled,SendType,SchoolYear,TermID,Attachment,SendArea,Creator,Ids ");
			stringBuilder.Append(" FROM JC_SchoolNotes ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000393E0 File Offset: 0x000375E0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_SchoolNotes ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00039450 File Offset: 0x00037650
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_SchoolNotes T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0003951C File Offset: 0x0003771C
		public DataSet GetFamilyInfosByStudent(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*  ");
			stringBuilder.Append(" FROM JC_FamilyInfos a LEFT JOIN dbo.JC_StudentFamily b ON a.ID=b.FamilyId LEFT JOIN dbo.JC_StudentInfos c ON b.StudentId=c.ID ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00039580 File Offset: 0x00037780
		public DataSet GetStudentInfosByFamily(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*  ");
			stringBuilder.Append(" FROM JC_StudentInfos a LEFT JOIN dbo.JC_StudentFamily b ON a.ID=b.StudentId LEFT JOIN dbo.JC_FamilyInfos c ON b.FamilyId=c.ID ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
