using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000080 RID: 128
	public class wpsl_apply_goods
	{
		// Token: 0x06000855 RID: 2133 RVA: 0x0008DCA0 File Offset: 0x0008BEA0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_apply_goods");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x0008DD08 File Offset: 0x0008BF08
		public bool Add(wpsl_apply_goods model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_apply_goods(");
			stringBuilder.Append("Id,ApplyNo,ColumnId,ColumnPath,SerialNo,Num)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ApplyNo,@ColumnId,@ColumnPath,@SerialNo,@Num)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Num", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ApplyNo;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.SerialNo;
			array[5].Value = model.Num;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0008DE50 File Offset: 0x0008C050
		public bool Update(wpsl_apply_goods model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_apply_goods set ");
			stringBuilder.Append("ApplyNo=@ApplyNo,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SerialNo=@SerialNo,");
			stringBuilder.Append("Num=@Num");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Num", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ApplyNo;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SerialNo;
			array[4].Value = model.Num;
			array[5].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x0008DFC0 File Offset: 0x0008C1C0
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_apply_goods ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0008E040 File Offset: 0x0008C240
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_apply_goods ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0008E09C File Offset: 0x0008C29C
		public wpsl_apply_goods GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ApplyNo,ColumnId,ColumnPath,SerialNo,Num from wpsl_apply_goods ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			wpsl_apply_goods wpsl_apply_goods = new wpsl_apply_goods();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_apply_goods result;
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

		// Token: 0x0600085B RID: 2139 RVA: 0x0008E154 File Offset: 0x0008C354
		public wpsl_apply_goods DataRowToModel(DataRow row)
		{
			wpsl_apply_goods wpsl_apply_goods = new wpsl_apply_goods();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_apply_goods.Id = new Guid(row["Id"].ToString());
				}
				if (row["ApplyNo"] != null)
				{
					wpsl_apply_goods.ApplyNo = row["ApplyNo"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_apply_goods.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_apply_goods.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SerialNo"] != null)
				{
					wpsl_apply_goods.SerialNo = row["SerialNo"].ToString();
				}
				if (row["Num"] != null && row["Num"].ToString() != "")
				{
					wpsl_apply_goods.Num = new int?(int.Parse(row["Num"].ToString()));
				}
			}
			return wpsl_apply_goods;
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0008E2F8 File Offset: 0x0008C4F8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ApplyNo,ColumnId,ColumnPath,SerialNo,Num ");
			stringBuilder.Append(" FROM wpsl_apply_goods ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0008E360 File Offset: 0x0008C560
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ApplyNo,ColumnId,ColumnPath,SerialNo,Num ");
			stringBuilder.Append(" FROM wpsl_apply_goods ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0008E40C File Offset: 0x0008C60C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_apply_goods ");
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

		// Token: 0x0600085F RID: 2143 RVA: 0x0008E480 File Offset: 0x0008C680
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_apply_goods T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0008E544 File Offset: 0x0008C744
		public DataSet GetList(int columnId, string ApplyNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ROW_NUMBER() OVER(ORDER BY ApplyNo  ) as No, a.*,ISNULL(b.Name,'') Name,ISNULL(b.Unit,'') Unit,LastEditTime from wpsl_apply_goods a LEFT JOIN dbo.wpsl_goods b ON a.SerialNo=b.SerialNo");
			stringBuilder.Append(" where a.ColumnId=@ColumnId and a.ApplyNo=@ApplyNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = ApplyNo;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0008E5C4 File Offset: 0x0008C7C4
		public DataSet GetGoodsList(int Top, string strWhere, string filedOrder, string filed = "wpsl_apply_goods.*,wpsl_goods.Name,wpsl_goods.TypeId,wpsl_goods.BrandId,wpsl_goods.Unit,wpsl_goods.Description")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(filed);
			stringBuilder.Append(" FROM wpsl_apply_goods LEFT JOIN wpsl_goods ON wpsl_goods.SerialNo=wpsl_apply_goods.SerialNo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0008E66C File Offset: 0x0008C86C
		public DataSet GetListbyapplyNo(string ApplyNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Id , ROW_NUMBER() OVER(ORDER BY a.SerialNo  ) as No ,b.BrandId,b.TypeId,b.Unit,a.Num,a.SerialNo from wpsl_apply_goods a left join wpsl_goods b on a.SerialNo = b.SerialNo ");
			if (ApplyNo != "")
			{
				stringBuilder.Append("  where ApplyNo= '" + ApplyNo + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0008E6C8 File Offset: 0x0008C8C8
		public DataSet Getstcokinfo(string ApplyNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.Id ,ROW_NUMBER() over( order by a.Id) as no,a.SerialNo,b.BrandId,b.TypeId,b.Unit,a.Num ,c.StockNum,d.Name  from wpsl_apply_goods a left join wpsl_goods b on a.SerialNo = b.SerialNo  left join wpsl_goods_stock c on a.SerialNo = c.SerialNo  LEFT JOIN wpsl_goods d ON a.SerialNo = d.SerialNo ");
			if (ApplyNo != "")
			{
				stringBuilder.Append("  where ApplyNo= '" + ApplyNo + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0008E724 File Offset: 0x0008C924
		public bool Exists(string SerialNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_apply_goods");
			stringBuilder.Append(" where SerialNo=@SerialNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = SerialNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0008E788 File Offset: 0x0008C988
		public DataSet GetSendInfo(string ApplyNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select RANK()  OVER (ORDER BY a.Id ASC) AS XUHAO, a.ApplyNo ApplyNo,Num,b.Name,Unit,d.CName CreatorName,b.SerialNo from wpsl_apply_goods a left join wpsl_goods b on a.SerialNo=b.SerialNo left join wpsl_apply c on a.ApplyNo=c.ApplyNo LEFT JOIN dbo.aspnet_Membership d on c.Applier=d.UserId ");
			if (ApplyNo != "")
			{
				stringBuilder.Append("  where a.ApplyNo= '" + ApplyNo + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0008E7E4 File Offset: 0x0008C9E4
		public DataSet GetPurchaseDetail(string ApplyNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ROW_NUMBER() OVER(ORDER BY a.SerialNo) as [No],b.Name GoodName,b.Unit,a.Num AS Number ");
			stringBuilder.Append(" FROM dbo.wpsl_apply_goods a LEFT JOIN dbo.wpsl_goods b ON a.SerialNo=b.SerialNo AND a.ColumnId=b.ColumnId where ApplyNo=@ApplyNo");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ApplyNo;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0008E848 File Offset: 0x0008CA48
		public DataSet GetgoodListbyapplyNo(string ApplyNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.Name,b.SerialNo,b.Unit,a.Num from wpsl_apply_goods a left join wpsl_goods b on a.SerialNo = b.SerialNo");
			if (ApplyNo != "")
			{
				stringBuilder.Append("  where a.ApplyNo= '" + ApplyNo + "'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
