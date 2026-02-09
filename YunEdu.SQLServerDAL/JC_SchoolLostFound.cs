using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000026 RID: 38
	public class JC_SchoolLostFound : IJC_SchoolLostFound
	{
		// Token: 0x06000209 RID: 521 RVA: 0x00020A6C File Offset: 0x0001EC6C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_SchoolLostFound_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00020AD0 File Offset: 0x0001ECD0
		public bool Add(JC_SchoolLostFound model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@LostName", SqlDbType.NVarChar, 100),
				new SqlParameter("@LostDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@Finder", SqlDbType.NVarChar, 100),
				new SqlParameter("@FinderContacts", SqlDbType.NVarChar, 255),
				new SqlParameter("@PickDate", SqlDbType.DateTime),
				new SqlParameter("@PickPlace", SqlDbType.NVarChar, 255),
				new SqlParameter("@FoundStatus", SqlDbType.Int, 4),
				new SqlParameter("@ReceiveDate", SqlDbType.DateTime),
				new SqlParameter("@Loser", SqlDbType.NVarChar, 100),
				new SqlParameter("@LoserContacts", SqlDbType.NVarChar, 255),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.LostName;
			array[4].Value = model.LostDesc;
			array[5].Value = model.Finder;
			array[6].Value = model.FinderContacts;
			array[7].Value = model.PickDate;
			array[8].Value = model.PickPlace;
			array[9].Value = model.FoundStatus;
			array[10].Value = model.ReceiveDate;
			array[11].Value = model.Loser;
			array[12].Value = model.LoserContacts;
			array[13].Value = model.LastEditDate;
			if (model.LastEditBy == Guid.Empty)
			{
				array[14].Value = DBNull.Value;
			}
			else
			{
				array[14].Value = model.LastEditBy;
			}
			array[15].Value = model.SchoolYear;
			array[16].Value = model.TermID;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_SchoolLostFound_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00020D90 File Offset: 0x0001EF90
		public bool Update(JC_SchoolLostFound model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@LostName", SqlDbType.NVarChar, 100),
				new SqlParameter("@LostDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@Finder", SqlDbType.NVarChar, 100),
				new SqlParameter("@FinderContacts", SqlDbType.NVarChar, 255),
				new SqlParameter("@PickDate", SqlDbType.DateTime),
				new SqlParameter("@PickPlace", SqlDbType.NVarChar, 255),
				new SqlParameter("@FoundStatus", SqlDbType.Int, 4),
				new SqlParameter("@ReceiveDate", SqlDbType.DateTime),
				new SqlParameter("@Loser", SqlDbType.NVarChar, 100),
				new SqlParameter("@LoserContacts", SqlDbType.NVarChar, 255),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.LostName;
			array[4].Value = model.LostDesc;
			array[5].Value = model.Finder;
			array[6].Value = model.FinderContacts;
			array[7].Value = model.PickDate;
			array[8].Value = model.PickPlace;
			array[9].Value = model.FoundStatus;
			array[10].Value = model.ReceiveDate;
			array[11].Value = model.Loser;
			array[12].Value = model.LoserContacts;
			array[13].Value = model.LastEditDate;
			array[14].Value = model.LastEditBy;
			array[15].Value = model.SchoolYear;
			array[16].Value = model.TermID;
			DbHelperSQL.RunProcedure("UP_JC_SchoolLostFound_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00021024 File Offset: 0x0001F224
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_SchoolLostFound_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00021084 File Offset: 0x0001F284
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_SchoolLostFound ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x000210E0 File Offset: 0x0001F2E0
		public JC_SchoolLostFound GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_SchoolLostFound jc_SchoolLostFound = new JC_SchoolLostFound();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_SchoolLostFound_GetModel", array, "ds", null);
			JC_SchoolLostFound result;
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

		// Token: 0x0600020F RID: 527 RVA: 0x0002117C File Offset: 0x0001F37C
		public JC_SchoolLostFound DataRowToModel(DataRow row)
		{
			JC_SchoolLostFound jc_SchoolLostFound = new JC_SchoolLostFound();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_SchoolLostFound.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_SchoolLostFound.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_SchoolLostFound.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["LostName"] != null)
				{
					jc_SchoolLostFound.LostName = row["LostName"].ToString();
				}
				if (row["LostDesc"] != null)
				{
					jc_SchoolLostFound.LostDesc = row["LostDesc"].ToString();
				}
				if (row["Finder"] != null)
				{
					jc_SchoolLostFound.Finder = row["Finder"].ToString();
				}
				if (row["FinderContacts"] != null)
				{
					jc_SchoolLostFound.FinderContacts = row["FinderContacts"].ToString();
				}
				if (row["PickDate"] != null && row["PickDate"].ToString() != "")
				{
					jc_SchoolLostFound.PickDate = new DateTime?(DateTime.Parse(row["PickDate"].ToString()));
				}
				if (row["PickPlace"] != null)
				{
					jc_SchoolLostFound.PickPlace = row["PickPlace"].ToString();
				}
				if (row["FoundStatus"] != null && row["FoundStatus"].ToString() != "")
				{
					jc_SchoolLostFound.FoundStatus = new int?(int.Parse(row["FoundStatus"].ToString()));
				}
				if (row["ReceiveDate"] != null && row["ReceiveDate"].ToString() != "")
				{
					jc_SchoolLostFound.ReceiveDate = new DateTime?(DateTime.Parse(row["ReceiveDate"].ToString()));
				}
				if (row["Loser"] != null)
				{
					jc_SchoolLostFound.Loser = row["Loser"].ToString();
				}
				if (row["LoserContacts"] != null)
				{
					jc_SchoolLostFound.LoserContacts = row["LoserContacts"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_SchoolLostFound.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_SchoolLostFound.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					jc_SchoolLostFound.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_SchoolLostFound.TermID = new Guid(row["TermID"].ToString());
				}
			}
			return jc_SchoolLostFound;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000215BC File Offset: 0x0001F7BC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,LostName,LostDesc,Finder,FinderContacts,PickDate,PickPlace,FoundStatus,ReceiveDate,Loser,LoserContacts,LastEditDate,LastEditBy,SchoolYear,TermID ");
			stringBuilder.Append(" FROM JC_SchoolLostFound ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00021624 File Offset: 0x0001F824
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,LostName,LostDesc,Finder,FinderContacts,PickDate,PickPlace,FoundStatus,ReceiveDate,Loser,LoserContacts,LastEditDate,LastEditBy,SchoolYear,TermID ");
			stringBuilder.Append(" FROM JC_SchoolLostFound ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x000216D0 File Offset: 0x0001F8D0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_SchoolLostFound ");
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

		// Token: 0x06000213 RID: 531 RVA: 0x00021744 File Offset: 0x0001F944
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
			stringBuilder.Append(")AS Row, T.*  from JC_SchoolLostFound T ");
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
