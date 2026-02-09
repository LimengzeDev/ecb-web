using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x02000003 RID: 3
	public class wpsl_apply_goods
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00003BA0 File Offset: 0x00001DA0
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

		// Token: 0x06000012 RID: 18 RVA: 0x00003C00 File Offset: 0x00001E00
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

		// Token: 0x06000013 RID: 19 RVA: 0x00003D28 File Offset: 0x00001F28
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

		// Token: 0x06000014 RID: 20 RVA: 0x00003E78 File Offset: 0x00002078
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

		// Token: 0x06000015 RID: 21 RVA: 0x00003EE0 File Offset: 0x000020E0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_apply_goods ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003F2C File Offset: 0x0000212C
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
			new wpsl_apply_goods();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003FCC File Offset: 0x000021CC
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

		// Token: 0x06000018 RID: 24 RVA: 0x00004128 File Offset: 0x00002328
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

		// Token: 0x06000019 RID: 25 RVA: 0x00004184 File Offset: 0x00002384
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

		// Token: 0x0600001A RID: 26 RVA: 0x0000421C File Offset: 0x0000241C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_apply_goods ");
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

		// Token: 0x0600001B RID: 27 RVA: 0x00004278 File Offset: 0x00002478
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

		// Token: 0x0600001C RID: 28 RVA: 0x0000432C File Offset: 0x0000252C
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

		// Token: 0x0600001D RID: 29 RVA: 0x000043A4 File Offset: 0x000025A4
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

		// Token: 0x0600001E RID: 30 RVA: 0x00004438 File Offset: 0x00002638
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

		// Token: 0x0600001F RID: 31 RVA: 0x00004488 File Offset: 0x00002688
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

		// Token: 0x06000020 RID: 32 RVA: 0x000044D8 File Offset: 0x000026D8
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

		// Token: 0x06000021 RID: 33 RVA: 0x00004534 File Offset: 0x00002734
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

		// Token: 0x06000022 RID: 34 RVA: 0x00004584 File Offset: 0x00002784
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
	}
}
