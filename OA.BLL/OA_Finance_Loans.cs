using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000010 RID: 16
	public class OA_Finance_Loans
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x0000C5EC File Offset: 0x0000A7EC
		public bool Exists(int LoanID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Finance_Loans");
			stringBuilder.Append(" where LoanID=@LoanID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LoanID", SqlDbType.Int, 4)
			};
			array[0].Value = LoanID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000C64C File Offset: 0x0000A84C
		public int Add(OA_Finance_Loanss model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Finance_Loans(");
			stringBuilder.Append("LoanName,LoanNo,PartAName,PartAFaren,PartAZhiZhao,PartAPhone,PartAPlace,PartAIdCard,PartBName,PartBFaren,PartBZhiZhao,PartBPhone,PartBPlace,PartBIdCard,LoanMoney,LoanContent,CreateUser,CreateTime,IsChecked,CheckUser,CheckTime,IsOver,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@LoanName,@LoanNo,@PartAName,@PartAFaren,@PartAZhiZhao,@PartAPhone,@PartAPlace,@PartAIdCard,@PartBName,@PartBFaren,@PartBZhiZhao,@PartBPhone,@PartBPlace,@PartBIdCard,@LoanMoney,@LoanContent,@CreateUser,@CreateTime,@IsChecked,@CheckUser,@CheckTime,@IsOver,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LoanName", SqlDbType.NVarChar, 50),
				new SqlParameter("@LoanNo", SqlDbType.VarChar, 50),
				new SqlParameter("@PartAName", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartAFaren", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartAZhiZhao", SqlDbType.VarChar, 50),
				new SqlParameter("@PartAPhone", SqlDbType.VarChar, 50),
				new SqlParameter("@PartAPlace", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartAIdCard", SqlDbType.VarChar, 50),
				new SqlParameter("@PartBName", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartBFaren", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartBZhiZhao", SqlDbType.VarChar, 50),
				new SqlParameter("@PartBPhone", SqlDbType.VarChar, 50),
				new SqlParameter("@PartBPlace", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartBIdCard", SqlDbType.VarChar, 50),
				new SqlParameter("@LoanMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@LoanContent", SqlDbType.NText),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.LoanName;
			array[1].Value = model.LoanNo;
			array[2].Value = model.PartAName;
			array[3].Value = model.PartAFaren;
			array[4].Value = model.PartAZhiZhao;
			array[5].Value = model.PartAPhone;
			array[6].Value = model.PartAPlace;
			array[7].Value = model.PartAIdCard;
			array[8].Value = model.PartBName;
			array[9].Value = model.PartBFaren;
			array[10].Value = model.PartBZhiZhao;
			array[11].Value = model.PartBPhone;
			array[12].Value = model.PartBPlace;
			array[13].Value = model.PartBIdCard;
			array[14].Value = model.LoanMoney;
			array[15].Value = model.LoanContent;
			array[16].Value = model.CreateUser;
			array[17].Value = model.CreateTime;
			array[18].Value = model.IsChecked;
			array[19].Value = model.CheckUser;
			array[20].Value = model.CheckTime;
			array[21].Value = model.IsOver;
			array[22].Value = model.AreaId;
			array[23].Value = model.AreaPath;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000C9E0 File Offset: 0x0000ABE0
		public bool Update(OA_Finance_Loanss model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Finance_Loans set ");
			stringBuilder.Append("LoanName=@LoanName,");
			stringBuilder.Append("LoanNo=@LoanNo,");
			stringBuilder.Append("PartAName=@PartAName,");
			stringBuilder.Append("PartAFaren=@PartAFaren,");
			stringBuilder.Append("PartAZhiZhao=@PartAZhiZhao,");
			stringBuilder.Append("PartAPhone=@PartAPhone,");
			stringBuilder.Append("PartAPlace=@PartAPlace,");
			stringBuilder.Append("PartAIdCard=@PartAIdCard,");
			stringBuilder.Append("PartBName=@PartBName,");
			stringBuilder.Append("PartBFaren=@PartBFaren,");
			stringBuilder.Append("PartBZhiZhao=@PartBZhiZhao,");
			stringBuilder.Append("PartBPhone=@PartBPhone,");
			stringBuilder.Append("PartBPlace=@PartBPlace,");
			stringBuilder.Append("PartBIdCard=@PartBIdCard,");
			stringBuilder.Append("LoanMoney=@LoanMoney,");
			stringBuilder.Append("LoanContent=@LoanContent,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("IsChecked=@IsChecked,");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("IsOver=@IsOver,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath");
			stringBuilder.Append(" where LoanID=@LoanID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LoanName", SqlDbType.NVarChar, 50),
				new SqlParameter("@LoanNo", SqlDbType.VarChar, 50),
				new SqlParameter("@PartAName", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartAFaren", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartAZhiZhao", SqlDbType.VarChar, 50),
				new SqlParameter("@PartAPhone", SqlDbType.VarChar, 50),
				new SqlParameter("@PartAPlace", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartAIdCard", SqlDbType.VarChar, 50),
				new SqlParameter("@PartBName", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartBFaren", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartBZhiZhao", SqlDbType.VarChar, 50),
				new SqlParameter("@PartBPhone", SqlDbType.VarChar, 50),
				new SqlParameter("@PartBPlace", SqlDbType.NVarChar, 50),
				new SqlParameter("@PartBIdCard", SqlDbType.VarChar, 50),
				new SqlParameter("@LoanMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@LoanContent", SqlDbType.NText),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@LoanID", SqlDbType.Int, 4)
			};
			array[0].Value = model.LoanName;
			array[1].Value = model.LoanNo;
			array[2].Value = model.PartAName;
			array[3].Value = model.PartAFaren;
			array[4].Value = model.PartAZhiZhao;
			array[5].Value = model.PartAPhone;
			array[6].Value = model.PartAPlace;
			array[7].Value = model.PartAIdCard;
			array[8].Value = model.PartBName;
			array[9].Value = model.PartBFaren;
			array[10].Value = model.PartBZhiZhao;
			array[11].Value = model.PartBPhone;
			array[12].Value = model.PartBPlace;
			array[13].Value = model.PartBIdCard;
			array[14].Value = model.LoanMoney;
			array[15].Value = model.LoanContent;
			array[16].Value = model.CreateUser;
			array[17].Value = model.CreateTime;
			array[18].Value = model.IsChecked;
			array[19].Value = model.CheckUser;
			array[20].Value = model.CheckTime;
			array[21].Value = model.IsOver;
			array[22].Value = model.AreaId;
			array[23].Value = model.AreaPath;
			array[24].Value = model.LoanID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000CE90 File Offset: 0x0000B090
		public bool Delete(int LoanID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Finance_Loans ");
			stringBuilder.Append(" where LoanID=@LoanID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LoanID", SqlDbType.Int, 4)
			};
			array[0].Value = LoanID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000CEF8 File Offset: 0x0000B0F8
		public bool DeleteList(string LoanIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Finance_Loans ");
			stringBuilder.Append(" where LoanID in (" + LoanIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000CF44 File Offset: 0x0000B144
		public OA_Finance_Loanss GetModel(int LoanID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 LoanID,LoanName,LoanNo,PartAName,PartAFaren,PartAZhiZhao,PartAPhone,PartAPlace,PartAIdCard,PartBName,PartBFaren,PartBZhiZhao,PartBPhone,PartBPlace,PartBIdCard,LoanMoney,LoanContent,CreateUser,CreateTime,IsChecked,CheckUser,CheckTime,IsOver,AreaId,AreaPath from OA_Finance_Loans ");
			stringBuilder.Append(" where LoanID=@LoanID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LoanID", SqlDbType.Int, 4)
			};
			array[0].Value = LoanID;
			new OA_Finance_Loanss();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000CFE4 File Offset: 0x0000B1E4
		public OA_Finance_Loanss DataRowToModel(DataRow row)
		{
			OA_Finance_Loanss oa_Finance_Loanss = new OA_Finance_Loanss();
			if (row != null)
			{
				if (row["LoanID"] != null && row["LoanID"].ToString() != "")
				{
					oa_Finance_Loanss.LoanID = int.Parse(row["LoanID"].ToString());
				}
				if (row["LoanName"] != null)
				{
					oa_Finance_Loanss.LoanName = row["LoanName"].ToString();
				}
				if (row["LoanNo"] != null)
				{
					oa_Finance_Loanss.LoanNo = row["LoanNo"].ToString();
				}
				if (row["PartAName"] != null)
				{
					oa_Finance_Loanss.PartAName = row["PartAName"].ToString();
				}
				if (row["PartAFaren"] != null)
				{
					oa_Finance_Loanss.PartAFaren = row["PartAFaren"].ToString();
				}
				if (row["PartAZhiZhao"] != null)
				{
					oa_Finance_Loanss.PartAZhiZhao = row["PartAZhiZhao"].ToString();
				}
				if (row["PartAPhone"] != null)
				{
					oa_Finance_Loanss.PartAPhone = row["PartAPhone"].ToString();
				}
				if (row["PartAPlace"] != null)
				{
					oa_Finance_Loanss.PartAPlace = row["PartAPlace"].ToString();
				}
				if (row["PartAIdCard"] != null)
				{
					oa_Finance_Loanss.PartAIdCard = row["PartAIdCard"].ToString();
				}
				if (row["PartBName"] != null)
				{
					oa_Finance_Loanss.PartBName = row["PartBName"].ToString();
				}
				if (row["PartBFaren"] != null)
				{
					oa_Finance_Loanss.PartBFaren = row["PartBFaren"].ToString();
				}
				if (row["PartBZhiZhao"] != null)
				{
					oa_Finance_Loanss.PartBZhiZhao = row["PartBZhiZhao"].ToString();
				}
				if (row["PartBPhone"] != null)
				{
					oa_Finance_Loanss.PartBPhone = row["PartBPhone"].ToString();
				}
				if (row["PartBPlace"] != null)
				{
					oa_Finance_Loanss.PartBPlace = row["PartBPlace"].ToString();
				}
				if (row["PartBIdCard"] != null)
				{
					oa_Finance_Loanss.PartBIdCard = row["PartBIdCard"].ToString();
				}
				if (row["LoanMoney"] != null && row["LoanMoney"].ToString() != "")
				{
					oa_Finance_Loanss.LoanMoney = new decimal?(decimal.Parse(row["LoanMoney"].ToString()));
				}
				if (row["LoanContent"] != null)
				{
					oa_Finance_Loanss.LoanContent = row["LoanContent"].ToString();
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Finance_Loanss.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Finance_Loanss.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["IsChecked"] != null && row["IsChecked"].ToString() != "")
				{
					if (row["IsChecked"].ToString() == "1" || row["IsChecked"].ToString().ToLower() == "true")
					{
						oa_Finance_Loanss.IsChecked = true;
					}
					else
					{
						oa_Finance_Loanss.IsChecked = false;
					}
				}
				if (row["CheckUser"] != null && row["CheckUser"].ToString() != "")
				{
					oa_Finance_Loanss.CheckUser = new Guid(row["CheckUser"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_Finance_Loanss.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					if (row["IsOver"].ToString() == "1" || row["IsOver"].ToString().ToLower() == "true")
					{
						oa_Finance_Loanss.IsOver = true;
					}
					else
					{
						oa_Finance_Loanss.IsOver = false;
					}
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_Finance_Loanss.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_Finance_Loanss.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_Finance_Loanss;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000D50C File Offset: 0x0000B70C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select LoanID,LoanName,LoanNo,PartAName,PartAFaren,PartAZhiZhao,PartAPhone,PartAPlace,PartAIdCard,PartBName,PartBFaren,PartBZhiZhao,PartBPhone,PartBPlace,PartBIdCard,LoanMoney,LoanContent,CreateUser,CreateTime,IsChecked,CheckUser,CheckTime,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Finance_Loans ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000D568 File Offset: 0x0000B768
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" LoanID,LoanName,LoanNo,PartAName,PartAFaren,PartAZhiZhao,PartAPhone,PartAPlace,PartAIdCard,PartBName,PartBFaren,PartBZhiZhao,PartBPhone,PartBPlace,PartBIdCard,LoanMoney,LoanContent,CreateUser,CreateTime,IsChecked,CheckUser,CheckTime,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Finance_Loans ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000D600 File Offset: 0x0000B800
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Finance_Loans ");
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

		// Token: 0x060000B3 RID: 179 RVA: 0x0000D65C File Offset: 0x0000B85C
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
				stringBuilder.Append("order by T.LoanID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Finance_Loans T ");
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
