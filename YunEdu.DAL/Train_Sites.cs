using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000030 RID: 48
	public class Train_Sites
	{
		// Token: 0x06000274 RID: 628 RVA: 0x00033840 File Offset: 0x00032840
		public bool Exists(Guid TrainSiteId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainSiteId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainSiteId;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_Sites_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x000338A4 File Offset: 0x000328A4
		public bool Add(Train_Sites model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainSiteId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ChargeUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SiteTitle", SqlDbType.VarChar, 100),
				new SqlParameter("@SiteUrl", SqlDbType.VarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 100),
				new SqlParameter("@QualifiedLevel", SqlDbType.VarChar, 20),
				new SqlParameter("@IsTeaching", SqlDbType.Bit, 1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime)
			};
			array[0].Value = model.TrainSiteId;
			array[1].Value = model.ChargeUserId;
			array[2].Value = model.SiteTitle;
			array[3].Value = model.SiteUrl;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.QualifiedLevel;
			array[7].Value = model.IsTeaching;
			array[8].Value = model.CreateDate;
			int num;
			DbHelperSQL.RunProcedure("Train_Sites_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00033A18 File Offset: 0x00032A18
		public bool Update(Train_Sites model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainSiteId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ChargeUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SiteTitle", SqlDbType.VarChar, 100),
				new SqlParameter("@SiteUrl", SqlDbType.VarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 100),
				new SqlParameter("@QualifiedLevel", SqlDbType.VarChar, 20),
				new SqlParameter("@IsTeaching", SqlDbType.Bit, 1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime)
			};
			array[0].Value = model.TrainSiteId;
			array[1].Value = model.ChargeUserId;
			array[2].Value = model.SiteTitle;
			array[3].Value = model.SiteUrl;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.QualifiedLevel;
			array[7].Value = model.IsTeaching;
			array[8].Value = model.CreateDate;
			DbHelperSQL.RunProcedure("Train_Sites_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00033B8C File Offset: 0x00032B8C
		public bool Delete(Guid TrainSiteId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainSiteId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainSiteId;
			DbHelperSQL.RunProcedure("Train_Sites_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00033BEC File Offset: 0x00032BEC
		public bool DeleteList(string TrainSiteIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_Sites ");
			stringBuilder.Append(" where TrainSiteId in (" + TrainSiteIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00033C48 File Offset: 0x00032C48
		public Train_Sites GetModel(Guid TrainSiteId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainSiteId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainSiteId;
			Train_Sites train_Sites = new Train_Sites();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Sites_GetModel", array, "ds", null);
			Train_Sites result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["TrainSiteId"] != null && dataSet.Tables[0].Rows[0]["TrainSiteId"].ToString() != "")
				{
					train_Sites.TrainSiteId = new Guid(dataSet.Tables[0].Rows[0]["TrainSiteId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ChargeUserId"] != null && dataSet.Tables[0].Rows[0]["ChargeUserId"].ToString() != "")
				{
					train_Sites.ChargeUserId = new Guid(dataSet.Tables[0].Rows[0]["ChargeUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SiteTitle"] != null && dataSet.Tables[0].Rows[0]["SiteTitle"].ToString() != "")
				{
					train_Sites.SiteTitle = dataSet.Tables[0].Rows[0]["SiteTitle"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["SiteUrl"] != null && dataSet.Tables[0].Rows[0]["SiteUrl"].ToString() != "")
				{
					train_Sites.SiteUrl = dataSet.Tables[0].Rows[0]["SiteUrl"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"] != null && dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_Sites.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnPath"] != null && dataSet.Tables[0].Rows[0]["ColumnPath"].ToString() != "")
				{
					train_Sites.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["CreateDate"] != null && dataSet.Tables[0].Rows[0]["CreateDate"].ToString() != "")
				{
					train_Sites.CreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsTeaching"] != null && dataSet.Tables[0].Rows[0]["IsTeaching"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsTeaching"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsTeaching"].ToString().ToLower() == "true")
					{
						train_Sites.IsTeaching = true;
					}
					else
					{
						train_Sites.IsTeaching = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["QualifiedLevel"] != null && dataSet.Tables[0].Rows[0]["QualifiedLevel"].ToString() != "")
				{
					train_Sites.QualifiedLevel = dataSet.Tables[0].Rows[0]["QualifiedLevel"].ToString();
				}
				result = train_Sites;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00034250 File Offset: 0x00033250
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Train_Sites ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x000342B8 File Offset: 0x000332B8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Train_Sites ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00034364 File Offset: 0x00033364
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_Sites ");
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

		// Token: 0x0600027D RID: 637 RVA: 0x000343D8 File Offset: 0x000333D8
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
				stringBuilder.Append("order by T.TrainSiteId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Train_Sites T ");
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
