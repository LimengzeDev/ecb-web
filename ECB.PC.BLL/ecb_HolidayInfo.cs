using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200001C RID: 28
	public class ecb_HolidayInfo
	{
		// Token: 0x06000167 RID: 359 RVA: 0x00015FA4 File Offset: 0x000141A4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_HolidayInfo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00016008 File Offset: 0x00014208
		public bool Add(ecb_HolidayInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_HolidayInfo(");
			stringBuilder.Append("Id,Years,Holiday,Type,Remark)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@Years,@Holiday,@Type,@Remark)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Years", SqlDbType.Int, 4),
				new SqlParameter("@Holiday", SqlDbType.Date, 3),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.Years;
			array[2].Value = model.Holiday;
			array[3].Value = model.Type;
			array[4].Value = model.Remark;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00016128 File Offset: 0x00014328
		public bool Update(ecb_HolidayInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_HolidayInfo set ");
			stringBuilder.Append("Years=@Years,");
			stringBuilder.Append("Holiday=@Holiday,");
			stringBuilder.Append("Type=@Type,");
			stringBuilder.Append("Remark=@Remark");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Years", SqlDbType.Int, 4),
				new SqlParameter("@Holiday", SqlDbType.Date, 3),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Years;
			array[1].Value = model.Holiday;
			array[2].Value = model.Type;
			array[3].Value = model.Remark;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00016264 File Offset: 0x00014464
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_HolidayInfo ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000162DC File Offset: 0x000144DC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_HolidayInfo ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00016334 File Offset: 0x00014534
		public ecb_HolidayInfo GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,Years,Holiday,Type,Remark from ecb_HolidayInfo ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_HolidayInfo ecb_HolidayInfo = new ecb_HolidayInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_HolidayInfo result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000163E4 File Offset: 0x000145E4
		public ecb_HolidayInfo DataRowToModel(DataRow row)
		{
			ecb_HolidayInfo ecb_HolidayInfo = new ecb_HolidayInfo();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_HolidayInfo.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["Years"] != null && row["Years"].ToString() != "";
				if (flag3)
				{
					ecb_HolidayInfo.Years = int.Parse(row["Years"].ToString());
				}
				bool flag4 = row["Holiday"] != null && row["Holiday"].ToString() != "";
				if (flag4)
				{
					ecb_HolidayInfo.Holiday = DateTime.Parse(row["Holiday"].ToString());
				}
				bool flag5 = row["Type"] != null && row["Type"].ToString() != "";
				if (flag5)
				{
					ecb_HolidayInfo.Type = int.Parse(row["Type"].ToString());
				}
				bool flag6 = row["Remark"] != null;
				if (flag6)
				{
					ecb_HolidayInfo.Remark = row["Remark"].ToString();
				}
			}
			return ecb_HolidayInfo;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00016570 File Offset: 0x00014770
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,Years,Holiday,Type,Remark ");
			stringBuilder.Append(" FROM ecb_HolidayInfo ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x000165D4 File Offset: 0x000147D4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,Years,Holiday,Type,Remark ");
			stringBuilder.Append(" FROM ecb_HolidayInfo ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00016678 File Offset: 0x00014878
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_HolidayInfo ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000166E8 File Offset: 0x000148E8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_HolidayInfo T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000167B4 File Offset: 0x000149B4
		public string GetMaxHoliDay(string Remark, int Years)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MAX(HoliDay) FROM ecb_HolidayInfo ");
			stringBuilder.Append(string.Concat(new string[]
			{
				" where Remark='",
				Remark,
				"' AND Years='",
				Years.ToString(),
				"'"
			}));
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag = single == null;
			string result;
			if (flag)
			{
				result = "";
			}
			else
			{
				result = single.ToString();
			}
			return result;
		}
	}
}
