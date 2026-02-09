using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000031 RID: 49
	public class Train_SiteUsers
	{
		// Token: 0x0600027F RID: 639 RVA: 0x000344A8 File Offset: 0x000334A8
		public bool Exists(Guid SiteUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SiteUserId;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_SiteUsers_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0003450C File Offset: 0x0003350C
		public bool Add(Train_SiteUsers model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JoinStyle", SqlDbType.Int, 4),
				new SqlParameter("@Achievement", SqlDbType.VarChar, 20),
				new SqlParameter("@PostDate", SqlDbType.DateTime),
				new SqlParameter("@StudyDate", SqlDbType.DateTime),
				new SqlParameter("@DocPath", SqlDbType.VarChar, 200),
				new SqlParameter("@IsOK", SqlDbType.Bit, 4),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SiteYear", SqlDbType.Int, 4),
				new SqlParameter("@CheckDate", SqlDbType.DateTime)
			};
			array[0].Value = model.SiteUserId;
			array[1].Value = model.TeacherId;
			array[2].Value = model.SiteUserId;
			array[3].Value = model.JoinStyle;
			array[4].Value = model.Achievement;
			array[5].Value = model.PostDate;
			array[6].Value = model.StudyDate;
			array[7].Value = model.DocPath;
			array[8].Value = model.IsOK;
			array[9].Value = model.IsCheck;
			array[10].Value = model.CheckUserId;
			array[11].Value = model.SiteYear;
			array[12].Value = model.CheckDate;
			int num;
			DbHelperSQL.RunProcedure("Train_SiteUsers_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0003471C File Offset: 0x0003371C
		public bool Update(Train_SiteUsers model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JoinStyle", SqlDbType.Int, 4),
				new SqlParameter("@Achievement", SqlDbType.VarChar, 20),
				new SqlParameter("@PostDate", SqlDbType.DateTime),
				new SqlParameter("@StudyDate", SqlDbType.DateTime),
				new SqlParameter("@DocPath", SqlDbType.VarChar, 200),
				new SqlParameter("@IsOK", SqlDbType.Bit, 4),
				new SqlParameter("@IsCheck", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SiteYear", SqlDbType.Int, 4),
				new SqlParameter("@CheckDate", SqlDbType.DateTime)
			};
			array[0].Value = model.SiteUserId;
			array[1].Value = model.TeacherId;
			array[2].Value = model.SiteId;
			array[3].Value = model.JoinStyle;
			array[4].Value = model.Achievement;
			array[5].Value = model.PostDate;
			array[6].Value = model.StudyDate;
			array[7].Value = model.DocPath;
			array[8].Value = model.IsOK;
			array[9].Value = model.IsCheck;
			array[10].Value = model.CheckUserId;
			array[11].Value = model.SiteYear;
			array[12].Value = model.CheckDate;
			DbHelperSQL.RunProcedure("Train_SiteUsers_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00034930 File Offset: 0x00033930
		public bool Delete(Guid SiteUserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SiteUserId;
			DbHelperSQL.RunProcedure("Train_SiteUsers_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00034990 File Offset: 0x00033990
		public bool DeleteList(string SiteUserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_SiteUsers ");
			stringBuilder.Append(" where SiteUserId in (" + SiteUserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x000349EC File Offset: 0x000339EC
		public Train_SiteUsers GetModel(Guid SiteUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SiteUserId;
			Train_SiteUsers train_SiteUsers = new Train_SiteUsers();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_SiteUsers_GetModel", array, "ds", null);
			Train_SiteUsers result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["SiteUserId"] != null && dataSet.Tables[0].Rows[0]["SiteUserId"].ToString() != "")
				{
					train_SiteUsers.SiteUserId = new Guid(dataSet.Tables[0].Rows[0]["SiteUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["TeacherId"] != null && dataSet.Tables[0].Rows[0]["TeacherId"].ToString() != "")
				{
					train_SiteUsers.TeacherId = new Guid(dataSet.Tables[0].Rows[0]["TeacherId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SiteId"] != null && dataSet.Tables[0].Rows[0]["SiteId"].ToString() != "")
				{
					train_SiteUsers.SiteId = new Guid(dataSet.Tables[0].Rows[0]["SiteId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["JoinStyle"] != null && dataSet.Tables[0].Rows[0]["JoinStyle"].ToString() != "")
				{
					train_SiteUsers.JoinStyle = new int?(int.Parse(dataSet.Tables[0].Rows[0]["JoinStyle"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["Achievement"] != null && dataSet.Tables[0].Rows[0]["Achievement"].ToString() != "")
				{
					train_SiteUsers.Achievement = dataSet.Tables[0].Rows[0]["Achievement"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["PostDate"] != null && dataSet.Tables[0].Rows[0]["PostDate"].ToString() != "")
				{
					train_SiteUsers.PostDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PostDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["StudyDate"] != null && dataSet.Tables[0].Rows[0]["StudyDate"].ToString() != "")
				{
					train_SiteUsers.StudyDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["StudyDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["DocPath"] != null && dataSet.Tables[0].Rows[0]["DocPath"].ToString() != "")
				{
					train_SiteUsers.DocPath = dataSet.Tables[0].Rows[0]["DocPath"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["IsOK"] != null && dataSet.Tables[0].Rows[0]["IsOK"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsOK"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsOK"].ToString().ToLower() == "true")
					{
						train_SiteUsers.IsOK = new bool?(true);
					}
					else
					{
						train_SiteUsers.IsOK = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCheck"] != null && dataSet.Tables[0].Rows[0]["IsCheck"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCheck"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCheck"].ToString().ToLower() == "true")
					{
						train_SiteUsers.IsCheck = new bool?(true);
					}
					else
					{
						train_SiteUsers.IsCheck = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["CheckUserId"] != null && dataSet.Tables[0].Rows[0]["CheckUserId"].ToString() != "")
				{
					train_SiteUsers.CheckUserId = new Guid(dataSet.Tables[0].Rows[0]["CheckUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CheckDate"] != null && dataSet.Tables[0].Rows[0]["CheckDate"].ToString() != "")
				{
					train_SiteUsers.CheckDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CheckDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["SiteYear"] != null && dataSet.Tables[0].Rows[0]["SiteYear"].ToString() != "")
				{
					train_SiteUsers.SiteYear = int.Parse(dataSet.Tables[0].Rows[0]["SiteYear"].ToString());
				}
				result = train_SiteUsers;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x000352C8 File Offset: 0x000342C8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Train_SiteUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00035330 File Offset: 0x00034330
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Train_SiteUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x000353DC File Offset: 0x000343DC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_SiteUsers ");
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

		// Token: 0x06000288 RID: 648 RVA: 0x00035450 File Offset: 0x00034450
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
				stringBuilder.Append("order by T.SiteUserId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Train_SiteUsers T ");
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
