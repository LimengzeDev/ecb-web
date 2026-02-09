using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x0200000D RID: 13
	public class ZB_MaintainReview
	{
		// Token: 0x060000AB RID: 171 RVA: 0x0000D0E0 File Offset: 0x0000B2E0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_MaintainReview");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000D148 File Offset: 0x0000B348
		public bool Add(ZB_MaintainReview model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_MaintainReview(");
			stringBuilder.Append("Id,MaintainId,XianXiang,PanDuan,JiQiao,ChangShi,CreateUserId,CreateTime,IsWrite)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@MaintainId,@XianXiang,@PanDuan,@JiQiao,@ChangShi,@CreateUserId,@CreateTime,@IsWrite)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@XianXiang", SqlDbType.NVarChar, -1),
				new SqlParameter("@PanDuan", SqlDbType.NVarChar, -1),
				new SqlParameter("@JiQiao", SqlDbType.NVarChar, -1),
				new SqlParameter("@ChangShi", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsWrite", SqlDbType.Bit)
			};
			array[0].Value = model.Id;
			array[1].Value = model.MaintainId;
			array[2].Value = model.XianXiang;
			array[3].Value = model.PanDuan;
			array[4].Value = model.JiQiao;
			array[5].Value = model.ChangShi;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.CreateTime;
			array[8].Value = model.IsWrite;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000D2F8 File Offset: 0x0000B4F8
		public bool Update(ZB_MaintainReview model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_MaintainReview set ");
			stringBuilder.Append("MaintainId=@MaintainId,");
			stringBuilder.Append("XianXiang=@XianXiang,");
			stringBuilder.Append("PanDuan=@PanDuan,");
			stringBuilder.Append("JiQiao=@JiQiao,");
			stringBuilder.Append("ChangShi=@ChangShi,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("IsWrite=@IsWrite");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@XianXiang", SqlDbType.NVarChar, -1),
				new SqlParameter("@PanDuan", SqlDbType.NVarChar, -1),
				new SqlParameter("@JiQiao", SqlDbType.NVarChar, -1),
				new SqlParameter("@ChangShi", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsWrite", SqlDbType.Bit),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.MaintainId;
			array[1].Value = model.XianXiang;
			array[2].Value = model.PanDuan;
			array[3].Value = model.JiQiao;
			array[4].Value = model.ChangShi;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.CreateTime;
			array[7].Value = model.IsWrite;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000D4F0 File Offset: 0x0000B6F0
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_MaintainReview ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000D570 File Offset: 0x0000B770
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_MaintainReview ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000D5CC File Offset: 0x0000B7CC
		public ZB_MaintainReview GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MaintainId,XianXiang,PanDuan,JiQiao,ChangShi,CreateUserId,CreateTime,IsWrite from ZB_MaintainReview ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_MaintainReview zb_MaintainReview = new ZB_MaintainReview();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_MaintainReview result;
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

		// Token: 0x060000B1 RID: 177 RVA: 0x0000D684 File Offset: 0x0000B884
		public ZB_MaintainReview DataRowToModel(DataRow row)
		{
			ZB_MaintainReview zb_MaintainReview = new ZB_MaintainReview();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_MaintainReview.Id = new Guid(row["Id"].ToString());
				}
				if (row["MaintainId"] != null && row["MaintainId"].ToString() != "")
				{
					zb_MaintainReview.MaintainId = new Guid(row["MaintainId"].ToString());
				}
				if (row["XianXiang"] != null)
				{
					zb_MaintainReview.XianXiang = row["XianXiang"].ToString();
				}
				if (row["PanDuan"] != null)
				{
					zb_MaintainReview.PanDuan = row["PanDuan"].ToString();
				}
				if (row["JiQiao"] != null)
				{
					zb_MaintainReview.JiQiao = row["JiQiao"].ToString();
				}
				if (row["ChangShi"] != null)
				{
					zb_MaintainReview.ChangShi = row["ChangShi"].ToString();
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					zb_MaintainReview.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					zb_MaintainReview.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["IsWrite"] != null && row["IsWrite"].ToString() != "")
				{
					if (row["IsWrite"].ToString() == "1" || row["IsWrite"].ToString().ToLower() == "true")
					{
						zb_MaintainReview.IsWrite = true;
					}
					else
					{
						zb_MaintainReview.IsWrite = false;
					}
				}
			}
			return zb_MaintainReview;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000D92C File Offset: 0x0000BB2C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,MaintainId,XianXiang,PanDuan,JiQiao,ChangShi,CreateUserId,CreateTime,IsWrite ");
			stringBuilder.Append(" FROM ZB_MaintainReview ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000D994 File Offset: 0x0000BB94
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,MaintainId,XianXiang,PanDuan,JiQiao,ChangShi,CreateUserId,CreateTime,IsWrite ");
			stringBuilder.Append(" FROM ZB_MaintainReview ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000DA40 File Offset: 0x0000BC40
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_MaintainReview ");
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

		// Token: 0x060000B5 RID: 181 RVA: 0x0000DAB4 File Offset: 0x0000BCB4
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
			stringBuilder.Append(")AS Row, T.*  from ZB_MaintainReview T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000DB78 File Offset: 0x0000BD78
		public bool Exists(string _where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_MaintainReview");
			if (_where != "")
			{
				stringBuilder.Append(" where " + _where);
			}
			return DbHelperSQL.Exists(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000DBD0 File Offset: 0x0000BDD0
		public ZB_MaintainReview GetModel(Guid MaintainId, int i)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MaintainId,XianXiang,PanDuan,JiQiao,ChangShi,CreateUserId,CreateTime,IsWrite from ZB_MaintainReview ");
			stringBuilder.Append(" where MaintainId=@MaintainId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintainId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MaintainId;
			ZB_MaintainReview zb_MaintainReview = new ZB_MaintainReview();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_MaintainReview result;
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
	}
}
