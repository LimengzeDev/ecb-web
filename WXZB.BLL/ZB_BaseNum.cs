using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000003 RID: 3
	public class ZB_BaseNum
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00003308 File Offset: 0x00001508
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_BaseNum");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003370 File Offset: 0x00001570
		public bool Add(ZB_BaseNum model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_BaseNum(");
			stringBuilder.Append("Id,ConfigId,TypeId,Count,IsCustom,CustomContent,UserId,CreateDate)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ConfigId,@TypeId,@Count,@IsCustom,@CustomContent,@UserId,@CreateDate)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@Count", SqlDbType.Int, 4),
				new SqlParameter("@IsCustom", SqlDbType.Bit, 1),
				new SqlParameter("@CustomContent", SqlDbType.NVarChar, 256),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ConfigId;
			array[2].Value = model.TypeId;
			array[3].Value = model.Count;
			array[4].Value = model.IsCustom;
			array[5].Value = model.CustomContent;
			array[6].Value = model.UserId;
			array[7].Value = model.CreateDate;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000350C File Offset: 0x0000170C
		public bool Update(ZB_BaseNum model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_BaseNum set ");
			stringBuilder.Append("ConfigId=@ConfigId,");
			stringBuilder.Append("TypeId=@TypeId,");
			stringBuilder.Append("Count=@Count,");
			stringBuilder.Append("IsCustom=@IsCustom,");
			stringBuilder.Append("CustomContent=@CustomContent,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CreateDate=@CreateDate");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@Count", SqlDbType.Int, 4),
				new SqlParameter("@IsCustom", SqlDbType.Bit, 1),
				new SqlParameter("@CustomContent", SqlDbType.NVarChar, 256),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ConfigId;
			array[1].Value = model.TypeId;
			array[2].Value = model.Count;
			array[3].Value = model.IsCustom;
			array[4].Value = model.CustomContent;
			array[5].Value = model.UserId;
			array[6].Value = model.CreateDate;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000036E4 File Offset: 0x000018E4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_BaseNum ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003764 File Offset: 0x00001964
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_BaseNum ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000037C0 File Offset: 0x000019C0
		public ZB_BaseNum GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ConfigId,TypeId,Count,IsCustom,CustomContent,UserId,CreateDate from ZB_BaseNum ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_BaseNum zb_BaseNum = new ZB_BaseNum();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_BaseNum result;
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

		// Token: 0x06000017 RID: 23 RVA: 0x00003878 File Offset: 0x00001A78
		public ZB_BaseNum DataRowToModel(DataRow row)
		{
			ZB_BaseNum zb_BaseNum = new ZB_BaseNum();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_BaseNum.Id = new Guid(row["Id"].ToString());
				}
				if (row["ConfigId"] != null && row["ConfigId"].ToString() != "")
				{
					zb_BaseNum.ConfigId = new Guid(row["ConfigId"].ToString());
				}
				if (row["TypeId"] != null && row["TypeId"].ToString() != "")
				{
					zb_BaseNum.TypeId = new int?(int.Parse(row["TypeId"].ToString()));
				}
				if (row["Count"] != null && row["Count"].ToString() != "")
				{
					zb_BaseNum.Count = new int?(int.Parse(row["Count"].ToString()));
				}
				if (row["IsCustom"] != null && row["IsCustom"].ToString() != "")
				{
					if (row["IsCustom"].ToString() == "1" || row["IsCustom"].ToString().ToLower() == "true")
					{
						zb_BaseNum.IsCustom = true;
					}
					else
					{
						zb_BaseNum.IsCustom = false;
					}
				}
				if (row["CustomContent"] != null)
				{
					zb_BaseNum.CustomContent = row["CustomContent"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					zb_BaseNum.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					zb_BaseNum.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
			}
			return zb_BaseNum;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003B48 File Offset: 0x00001D48
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ConfigId,TypeId,Count,IsCustom,CustomContent,UserId,CreateDate ");
			stringBuilder.Append(" FROM ZB_BaseNum ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ConfigId,TypeId,Count,IsCustom,CustomContent,UserId,CreateDate ");
			stringBuilder.Append(" FROM ZB_BaseNum ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003C5C File Offset: 0x00001E5C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_BaseNum ");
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

		// Token: 0x0600001B RID: 27 RVA: 0x00003CD0 File Offset: 0x00001ED0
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ZB_BaseNum T ");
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
