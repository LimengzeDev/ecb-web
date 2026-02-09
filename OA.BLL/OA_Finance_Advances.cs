using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200000F RID: 15
	public class OA_Finance_Advances
	{
		// Token: 0x0600009D RID: 157 RVA: 0x0000B81C File Offset: 0x00009A1C
		public bool Exists(int AdvanceID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Finance_Advances");
			stringBuilder.Append(" where AdvanceID=@AdvanceID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AdvanceID", SqlDbType.Int, 4)
			};
			array[0].Value = AdvanceID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000B87C File Offset: 0x00009A7C
		public int Add(OA_Finance_Advances model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Finance_Advances(");
			stringBuilder.Append("AdvanceUser,AdvanceTime,AdvanceReason,AdvanceMoney,HuanKuanTime,IsChecked,CheckTime,CheckUser,IsAccept,AcceptTime,IsHuanKuan,IsOver,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@AdvanceUser,@AdvanceTime,@AdvanceReason,@AdvanceMoney,@HuanKuanTime,@IsChecked,@CheckTime,@CheckUser,@IsAccept,@AcceptTime,@IsHuanKuan,@IsOver,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AdvanceUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AdvanceTime", SqlDbType.DateTime),
				new SqlParameter("@AdvanceReason", SqlDbType.NVarChar, 500),
				new SqlParameter("@AdvanceMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@HuanKuanTime", SqlDbType.DateTime),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsAccept", SqlDbType.Bit, 1),
				new SqlParameter("@AcceptTime", SqlDbType.DateTime),
				new SqlParameter("@IsHuanKuan", SqlDbType.Bit, 1),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.AdvanceUser;
			array[1].Value = model.AdvanceTime;
			array[2].Value = model.AdvanceReason;
			array[3].Value = model.AdvanceMoney;
			array[4].Value = model.HuanKuanTime;
			array[5].Value = model.IsChecked;
			array[6].Value = model.CheckTime;
			array[7].Value = model.CheckUser;
			array[8].Value = model.IsAccept;
			array[9].Value = model.AcceptTime;
			array[10].Value = model.IsHuanKuan;
			array[11].Value = model.IsOver;
			array[12].Value = model.AreaId;
			array[13].Value = model.AreaPath;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000BAD4 File Offset: 0x00009CD4
		public bool Update(OA_Finance_Advances model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Finance_Advances set ");
			stringBuilder.Append("AdvanceUser=@AdvanceUser,");
			stringBuilder.Append("AdvanceTime=@AdvanceTime,");
			stringBuilder.Append("AdvanceReason=@AdvanceReason,");
			stringBuilder.Append("AdvanceMoney=@AdvanceMoney,");
			stringBuilder.Append("HuanKuanTime=@HuanKuanTime,");
			stringBuilder.Append("IsChecked=@IsChecked,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("IsAccept=@IsAccept,");
			stringBuilder.Append("AcceptTime=@AcceptTime,");
			stringBuilder.Append("IsHuanKuan=@IsHuanKuan,");
			stringBuilder.Append("IsOver=@IsOver,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath");
			stringBuilder.Append(" where AdvanceID=@AdvanceID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AdvanceUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AdvanceTime", SqlDbType.DateTime),
				new SqlParameter("@AdvanceReason", SqlDbType.NVarChar, 500),
				new SqlParameter("@AdvanceMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@HuanKuanTime", SqlDbType.DateTime),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsAccept", SqlDbType.Bit, 1),
				new SqlParameter("@AcceptTime", SqlDbType.DateTime),
				new SqlParameter("@IsHuanKuan", SqlDbType.Bit, 1),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@AdvanceID", SqlDbType.Int, 4)
			};
			array[0].Value = model.AdvanceUser;
			array[1].Value = model.AdvanceTime;
			array[2].Value = model.AdvanceReason;
			array[3].Value = model.AdvanceMoney;
			array[4].Value = model.HuanKuanTime;
			array[5].Value = model.IsChecked;
			array[6].Value = model.CheckTime;
			array[7].Value = model.CheckUser;
			array[8].Value = model.IsAccept;
			array[9].Value = model.AcceptTime;
			array[10].Value = model.IsHuanKuan;
			array[11].Value = model.IsOver;
			array[12].Value = model.AreaId;
			array[13].Value = model.AreaPath;
			array[14].Value = model.AdvanceID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000BDD0 File Offset: 0x00009FD0
		public bool Delete(int AdvanceID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Finance_Advances ");
			stringBuilder.Append(" where AdvanceID=@AdvanceID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AdvanceID", SqlDbType.Int, 4)
			};
			array[0].Value = AdvanceID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000BE38 File Offset: 0x0000A038
		public bool DeleteList(string AdvanceIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Finance_Advances ");
			stringBuilder.Append(" where AdvanceID in (" + AdvanceIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000BE84 File Offset: 0x0000A084
		public OA_Finance_Advances GetModel(int AdvanceID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 AdvanceID,AdvanceUser,AdvanceTime,AdvanceReason,AdvanceMoney,HuanKuanTime,IsChecked,CheckTime,CheckUser,IsAccept,AcceptTime,IsHuanKuan,IsOver,AreaId,AreaPath from OA_Finance_Advances ");
			stringBuilder.Append(" where AdvanceID=@AdvanceID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AdvanceID", SqlDbType.Int, 4)
			};
			array[0].Value = AdvanceID;
			new OA_Finance_Advances();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000BF24 File Offset: 0x0000A124
		public OA_Finance_Advances DataRowToModel(DataRow row)
		{
			OA_Finance_Advances oa_Finance_Advances = new OA_Finance_Advances();
			if (row != null)
			{
				if (row["AdvanceID"] != null && row["AdvanceID"].ToString() != "")
				{
					oa_Finance_Advances.AdvanceID = int.Parse(row["AdvanceID"].ToString());
				}
				if (row["AdvanceUser"] != null && row["AdvanceUser"].ToString() != "")
				{
					oa_Finance_Advances.AdvanceUser = new Guid(row["AdvanceUser"].ToString());
				}
				if (row["AdvanceTime"] != null && row["AdvanceTime"].ToString() != "")
				{
					oa_Finance_Advances.AdvanceTime = new DateTime?(DateTime.Parse(row["AdvanceTime"].ToString()));
				}
				if (row["AdvanceReason"] != null)
				{
					oa_Finance_Advances.AdvanceReason = row["AdvanceReason"].ToString();
				}
				if (row["AdvanceMoney"] != null && row["AdvanceMoney"].ToString() != "")
				{
					oa_Finance_Advances.AdvanceMoney = new decimal?(decimal.Parse(row["AdvanceMoney"].ToString()));
				}
				if (row["HuanKuanTime"] != null && row["HuanKuanTime"].ToString() != "")
				{
					oa_Finance_Advances.HuanKuanTime = new DateTime?(DateTime.Parse(row["HuanKuanTime"].ToString()));
				}
				if (row["IsChecked"] != null && row["IsChecked"].ToString() != "")
				{
					if (row["IsChecked"].ToString() == "1" || row["IsChecked"].ToString().ToLower() == "true")
					{
						oa_Finance_Advances.IsChecked = true;
					}
					else
					{
						oa_Finance_Advances.IsChecked = false;
					}
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_Finance_Advances.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["CheckUser"] != null && row["CheckUser"].ToString() != "")
				{
					oa_Finance_Advances.CheckUser = new Guid(row["CheckUser"].ToString());
				}
				if (row["IsAccept"] != null && row["IsAccept"].ToString() != "")
				{
					if (row["IsAccept"].ToString() == "1" || row["IsAccept"].ToString().ToLower() == "true")
					{
						oa_Finance_Advances.IsAccept = true;
					}
					else
					{
						oa_Finance_Advances.IsAccept = false;
					}
				}
				if (row["AcceptTime"] != null && row["AcceptTime"].ToString() != "")
				{
					oa_Finance_Advances.AcceptTime = new DateTime?(DateTime.Parse(row["AcceptTime"].ToString()));
				}
				if (row["IsHuanKuan"] != null && row["IsHuanKuan"].ToString() != "")
				{
					if (row["IsHuanKuan"].ToString() == "1" || row["IsHuanKuan"].ToString().ToLower() == "true")
					{
						oa_Finance_Advances.IsHuanKuan = true;
					}
					else
					{
						oa_Finance_Advances.IsHuanKuan = false;
					}
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					if (row["IsOver"].ToString() == "1" || row["IsOver"].ToString().ToLower() == "true")
					{
						oa_Finance_Advances.IsOver = true;
					}
					else
					{
						oa_Finance_Advances.IsOver = false;
					}
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_Finance_Advances.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_Finance_Advances.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_Finance_Advances;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000C3E0 File Offset: 0x0000A5E0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select AdvanceID,AdvanceUser,AdvanceTime,AdvanceReason,AdvanceMoney,HuanKuanTime,IsChecked,CheckTime,CheckUser,IsAccept,AcceptTime,IsHuanKuan,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Finance_Advances ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000C43C File Offset: 0x0000A63C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" AdvanceID,AdvanceUser,AdvanceTime,AdvanceReason,AdvanceMoney,HuanKuanTime,IsChecked,CheckTime,CheckUser,IsAccept,AcceptTime,IsHuanKuan,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Finance_Advances ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000C4D4 File Offset: 0x0000A6D4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Finance_Advances ");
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

		// Token: 0x060000A7 RID: 167 RVA: 0x0000C530 File Offset: 0x0000A730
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
				stringBuilder.Append("order by T.AdvanceID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Finance_Advances T ");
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
