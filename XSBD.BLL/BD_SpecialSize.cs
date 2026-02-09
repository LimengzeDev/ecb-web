using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSBD.Model;
using YunEdu.DBUtility;

namespace XSBD.BLL
{
	// Token: 0x02000006 RID: 6
	public class BD_SpecialSize
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00004A08 File Offset: 0x00002C08
		public bool Exists(Guid BD_Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from BD_SpecialSize");
			stringBuilder.Append(" where BD_Id=@BD_Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@BD_Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = BD_Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004A70 File Offset: 0x00002C70
		public bool Add(BD_SpecialSize model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into BD_SpecialSize(");
			stringBuilder.Append("BD_Id,YaoWei,ShenGao)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@BD_Id,@YaoWei,@ShenGao)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@BD_Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@YaoWei", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShenGao", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.BD_Id;
			array[1].Value = model.YaoWei;
			array[2].Value = model.ShenGao;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004B50 File Offset: 0x00002D50
		public bool Update(BD_SpecialSize model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update BD_SpecialSize set ");
			stringBuilder.Append("YaoWei=@YaoWei,");
			stringBuilder.Append("ShenGao=@ShenGao");
			stringBuilder.Append(" where BD_Id=@BD_Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@YaoWei", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShenGao", SqlDbType.NVarChar, 50),
				new SqlParameter("@BD_Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.YaoWei;
			array[1].Value = model.ShenGao;
			array[2].Value = model.BD_Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004C30 File Offset: 0x00002E30
		public bool Delete(Guid BD_Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_SpecialSize ");
			stringBuilder.Append(" where BD_Id=@BD_Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@BD_Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = BD_Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004CB0 File Offset: 0x00002EB0
		public bool DeleteList(string BD_Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_SpecialSize ");
			stringBuilder.Append(" where BD_Id in (" + BD_Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004D0C File Offset: 0x00002F0C
		public BD_SpecialSize GetModel(Guid BD_Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 BD_Id,YaoWei,ShenGao from BD_SpecialSize ");
			stringBuilder.Append(" where BD_Id=@BD_Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@BD_Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = BD_Id;
			BD_SpecialSize bd_SpecialSize = new BD_SpecialSize();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			BD_SpecialSize result;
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

		// Token: 0x0600003D RID: 61 RVA: 0x00004DC4 File Offset: 0x00002FC4
		public BD_SpecialSize DataRowToModel(DataRow row)
		{
			BD_SpecialSize bd_SpecialSize = new BD_SpecialSize();
			if (row != null)
			{
				if (row["BD_Id"] != null && row["BD_Id"].ToString() != "")
				{
					bd_SpecialSize.BD_Id = new Guid(row["BD_Id"].ToString());
				}
				if (row["YaoWei"] != null)
				{
					bd_SpecialSize.YaoWei = row["YaoWei"].ToString();
				}
				if (row["ShenGao"] != null)
				{
					bd_SpecialSize.ShenGao = row["ShenGao"].ToString();
				}
			}
			return bd_SpecialSize;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00004E90 File Offset: 0x00003090
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select BD_Id,YaoWei,ShenGao ");
			stringBuilder.Append(" FROM BD_SpecialSize ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004EF8 File Offset: 0x000030F8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" BD_Id,YaoWei,ShenGao ");
			stringBuilder.Append(" FROM BD_SpecialSize ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004FA4 File Offset: 0x000031A4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM BD_SpecialSize ");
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

		// Token: 0x06000041 RID: 65 RVA: 0x00005018 File Offset: 0x00003218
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
				stringBuilder.Append("order by T.BD_Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from BD_SpecialSize T ");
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
