using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000041 RID: 65
	public class OA_KYXM_ProjectZong
	{
		// Token: 0x0600036D RID: 877 RVA: 0x0003A5CC File Offset: 0x000387CC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_KYXM_ProjectZong");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0003A62C File Offset: 0x0003882C
		public bool Add(OA_KYXM_ProjectZong model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_KYXM_ProjectZong(");
			stringBuilder.Append("ID,ProjectId,ComeFrom,WenHao)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ProjectId,@ComeFrom,@WenHao)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ComeFrom", SqlDbType.NVarChar, -1),
				new SqlParameter("@WenHao", SqlDbType.NVarChar, 100)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ProjectId;
			array[2].Value = model.ComeFrom;
			array[3].Value = model.WenHao;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0003A714 File Offset: 0x00038914
		public bool Update(OA_KYXM_ProjectZong model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_KYXM_ProjectZong set ");
			stringBuilder.Append("ProjectId=@ProjectId,");
			stringBuilder.Append("ComeFrom=@ComeFrom,");
			stringBuilder.Append("WenHao=@WenHao");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ComeFrom", SqlDbType.NVarChar, -1),
				new SqlParameter("@WenHao", SqlDbType.NVarChar, 100),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ProjectId;
			array[1].Value = model.ComeFrom;
			array[2].Value = model.WenHao;
			array[3].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0003A808 File Offset: 0x00038A08
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_ProjectZong ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0003A870 File Offset: 0x00038A70
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_KYXM_ProjectZong ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0003A8BC File Offset: 0x00038ABC
		public OA_KYXM_ProjectZong GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ProjectId,ComeFrom,WenHao from OA_KYXM_ProjectZong ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new OA_KYXM_ProjectZong();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0003A95C File Offset: 0x00038B5C
		public OA_KYXM_ProjectZong DataRowToModel(DataRow row)
		{
			OA_KYXM_ProjectZong oa_KYXM_ProjectZong = new OA_KYXM_ProjectZong();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					oa_KYXM_ProjectZong.ID = new Guid(row["ID"].ToString());
				}
				if (row["ProjectId"] != null && row["ProjectId"].ToString() != "")
				{
					oa_KYXM_ProjectZong.ProjectId = new Guid(row["ProjectId"].ToString());
				}
				if (row["ComeFrom"] != null)
				{
					oa_KYXM_ProjectZong.ComeFrom = row["ComeFrom"].ToString();
				}
				if (row["WenHao"] != null)
				{
					oa_KYXM_ProjectZong.WenHao = row["WenHao"].ToString();
				}
			}
			return oa_KYXM_ProjectZong;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0003AA44 File Offset: 0x00038C44
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ProjectId,ComeFrom,WenHao ");
			stringBuilder.Append(" FROM OA_KYXM_ProjectZong ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0003AAA0 File Offset: 0x00038CA0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ProjectId,ComeFrom,WenHao ");
			stringBuilder.Append(" FROM OA_KYXM_ProjectZong ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0003AB38 File Offset: 0x00038D38
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_KYXM_ProjectZong ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0003AB94 File Offset: 0x00038D94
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
			stringBuilder.Append(")AS Row, T.*  from OA_KYXM_ProjectZong T ");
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
