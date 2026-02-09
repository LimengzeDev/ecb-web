using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000027 RID: 39
	public class JC_SchoolNotes : IJC_SchoolNotes
	{
		// Token: 0x06000215 RID: 533 RVA: 0x00021814 File Offset: 0x0001FA14
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_SchoolNotes_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00021878 File Offset: 0x0001FA78
		public bool Add(JC_SchoolNotes model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NChar, 100),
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
			int num;
			DbHelperSQL.RunProcedure("UP_JC_SchoolNotes_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00021B08 File Offset: 0x0001FD08
		public bool Update(JC_SchoolNotes model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NChar, 100),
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
			DbHelperSQL.RunProcedure("UP_JC_SchoolNotes_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00021D9C File Offset: 0x0001FF9C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_SchoolNotes_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00021DFC File Offset: 0x0001FFFC
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_SchoolNotes ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00021E58 File Offset: 0x00020058
		public JC_SchoolNotes GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_SchoolNotes jc_SchoolNotes = new JC_SchoolNotes();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_SchoolNotes_GetModel", array, "ds", null);
			JC_SchoolNotes result;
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

		// Token: 0x0600021B RID: 539 RVA: 0x00021EF4 File Offset: 0x000200F4
		public JC_SchoolNotes DataRowToModel(DataRow row)
		{
			JC_SchoolNotes jc_SchoolNotes = new JC_SchoolNotes();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_SchoolNotes.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_SchoolNotes.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_SchoolNotes.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["NoteTitle"] != null)
				{
					jc_SchoolNotes.NoteTitle = row["NoteTitle"].ToString();
				}
				if (row["NoteContent"] != null)
				{
					jc_SchoolNotes.NoteContent = row["NoteContent"].ToString();
				}
				if (row["NoteDate"] != null && row["NoteDate"].ToString() != "")
				{
					jc_SchoolNotes.NoteDate = new DateTime?(DateTime.Parse(row["NoteDate"].ToString()));
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					jc_SchoolNotes.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["NoteType"] != null && row["NoteType"].ToString() != "")
				{
					jc_SchoolNotes.NoteType = new int?(int.Parse(row["NoteType"].ToString()));
				}
				if (row["IsRemind"] != null && row["IsRemind"].ToString() != "")
				{
					if (row["IsRemind"].ToString() == "1" || row["IsRemind"].ToString().ToLower() == "true")
					{
						jc_SchoolNotes.IsRemind = true;
					}
					else
					{
						jc_SchoolNotes.IsRemind = false;
					}
				}
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					if (row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true")
					{
						jc_SchoolNotes.IsEnabled = true;
					}
					else
					{
						jc_SchoolNotes.IsEnabled = false;
					}
				}
				if (row["SendType"] != null && row["SendType"].ToString() != "")
				{
					jc_SchoolNotes.SendType = int.Parse(row["SendType"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					jc_SchoolNotes.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_SchoolNotes.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["Attachment"] != null)
				{
					jc_SchoolNotes.Attachment = row["Attachment"].ToString();
				}
				if (row["SendArea"] != null)
				{
					jc_SchoolNotes.SendArea = row["SendArea"].ToString();
				}
				if (row["Creator"] != null)
				{
					jc_SchoolNotes.Creator = row["Creator"].ToString();
				}
				if (row["Ids"] != null)
				{
					jc_SchoolNotes.Ids = row["Ids"].ToString();
				}
			}
			return jc_SchoolNotes;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x000223CC File Offset: 0x000205CC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_SchoolNotes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00022434 File Offset: 0x00020634
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" *");
			stringBuilder.Append(" FROM JC_SchoolNotes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000224E0 File Offset: 0x000206E0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_SchoolNotes ");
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

		// Token: 0x0600021F RID: 543 RVA: 0x00022554 File Offset: 0x00020754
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
			stringBuilder.Append(")AS Row, T.*  from JC_SchoolNotes T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
