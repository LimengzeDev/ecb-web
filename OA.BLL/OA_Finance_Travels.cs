using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000012 RID: 18
	public class OA_Finance_Travels
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x0000DFFC File Offset: 0x0000C1FC
		public bool Exists(int TravelID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Finance_Travels");
			stringBuilder.Append(" where TravelID=@TravelID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TravelID", SqlDbType.Int, 4)
			};
			array[0].Value = TravelID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000E05C File Offset: 0x0000C25C
		public int Add(OA_Finance_Travels model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Finance_Travels(");
			stringBuilder.Append("TravelNo,TravelName,UserID,CreateTime,ReMark,TotalMoney,IsChecked,CheckUser,CheckTime,CheckMark,IsOver,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@TravelNo,@TravelName,@UserID,@CreateTime,@ReMark,@TotalMoney,@IsChecked,@CheckUser,@CheckTime,@CheckMark,@IsOver,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TravelNo", SqlDbType.VarChar, 50),
				new SqlParameter("@TravelName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ReMark", SqlDbType.NVarChar, 255),
				new SqlParameter("@TotalMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@CheckMark", SqlDbType.VarChar, 255),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.TravelNo;
			array[1].Value = model.TravelName;
			array[2].Value = Guid.NewGuid();
			array[3].Value = model.CreateTime;
			array[4].Value = model.ReMark;
			array[5].Value = model.TotalMoney;
			array[6].Value = model.IsChecked;
			array[7].Value = Guid.NewGuid();
			array[8].Value = model.CheckTime;
			array[9].Value = model.CheckMark;
			array[10].Value = model.IsOver;
			array[11].Value = model.AreaId;
			array[12].Value = model.AreaPath;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000E288 File Offset: 0x0000C488
		public bool Update(OA_Finance_Travels model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Finance_Travels set ");
			stringBuilder.Append("TravelNo=@TravelNo,");
			stringBuilder.Append("TravelName=@TravelName,");
			stringBuilder.Append("UserID=@UserID,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("ReMark=@ReMark,");
			stringBuilder.Append("TotalMoney=@TotalMoney,");
			stringBuilder.Append("IsChecked=@IsChecked,");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("CheckMark=@CheckMark,");
			stringBuilder.Append("IsOver=@IsOver,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath");
			stringBuilder.Append(" where TravelID=@TravelID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TravelNo", SqlDbType.VarChar, 50),
				new SqlParameter("@TravelName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ReMark", SqlDbType.NVarChar, 255),
				new SqlParameter("@TotalMoney", SqlDbType.Decimal, 9),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@CheckMark", SqlDbType.VarChar, 255),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@TravelID", SqlDbType.Int, 4)
			};
			array[0].Value = model.TravelNo;
			array[1].Value = model.TravelName;
			array[2].Value = model.UserID;
			array[3].Value = model.CreateTime;
			array[4].Value = model.ReMark;
			array[5].Value = model.TotalMoney;
			array[6].Value = model.IsChecked;
			array[7].Value = model.CheckUser;
			array[8].Value = model.CheckTime;
			array[9].Value = model.CheckMark;
			array[10].Value = model.IsOver;
			array[11].Value = model.AreaId;
			array[12].Value = model.AreaPath;
			array[13].Value = model.TravelID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000E550 File Offset: 0x0000C750
		public bool Delete(int TravelID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Finance_Travels ");
			stringBuilder.Append(" where TravelID=@TravelID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TravelID", SqlDbType.Int, 4)
			};
			array[0].Value = TravelID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000E5B8 File Offset: 0x0000C7B8
		public bool DeleteList(string TravelIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Finance_Travels ");
			stringBuilder.Append(" where TravelID in (" + TravelIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000E604 File Offset: 0x0000C804
		public OA_Finance_Travels GetModel(int TravelID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 TravelID,TravelNo,TravelName,UserID,CreateTime,ReMark,TotalMoney,IsChecked,CheckUser,CheckTime,CheckMark,IsOver,AreaId,AreaPath from OA_Finance_Travels ");
			stringBuilder.Append(" where TravelID=@TravelID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TravelID", SqlDbType.Int, 4)
			};
			array[0].Value = TravelID;
			new OA_Finance_Travels();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
		public OA_Finance_Travels DataRowToModel(DataRow row)
		{
			OA_Finance_Travels oa_Finance_Travels = new OA_Finance_Travels();
			if (row != null)
			{
				if (row["TravelID"] != null && row["TravelID"].ToString() != "")
				{
					oa_Finance_Travels.TravelID = int.Parse(row["TravelID"].ToString());
				}
				if (row["TravelNo"] != null)
				{
					oa_Finance_Travels.TravelNo = row["TravelNo"].ToString();
				}
				if (row["TravelName"] != null)
				{
					oa_Finance_Travels.TravelName = row["TravelName"].ToString();
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					oa_Finance_Travels.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Finance_Travels.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ReMark"] != null)
				{
					oa_Finance_Travels.ReMark = row["ReMark"].ToString();
				}
				if (row["TotalMoney"] != null && row["TotalMoney"].ToString() != "")
				{
					oa_Finance_Travels.TotalMoney = new decimal?(decimal.Parse(row["TotalMoney"].ToString()));
				}
				if (row["IsChecked"] != null && row["IsChecked"].ToString() != "")
				{
					if (row["IsChecked"].ToString() == "1" || row["IsChecked"].ToString().ToLower() == "true")
					{
						oa_Finance_Travels.IsChecked = true;
					}
					else
					{
						oa_Finance_Travels.IsChecked = false;
					}
				}
				if (row["CheckUser"] != null && row["CheckUser"].ToString() != "")
				{
					oa_Finance_Travels.CheckUser = new Guid(row["CheckUser"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_Finance_Travels.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["CheckMark"] != null)
				{
					oa_Finance_Travels.CheckMark = row["CheckMark"].ToString();
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					if (row["IsOver"].ToString() == "1" || row["IsOver"].ToString().ToLower() == "true")
					{
						oa_Finance_Travels.IsOver = true;
					}
					else
					{
						oa_Finance_Travels.IsOver = false;
					}
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_Finance_Travels.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_Finance_Travels.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_Finance_Travels;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000EA4C File Offset: 0x0000CC4C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TravelID,TravelNo,TravelName,UserID,CreateTime,ReMark,TotalMoney,IsChecked,CheckUser,CheckTime,CheckMark,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Finance_Travels ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000EAA8 File Offset: 0x0000CCA8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TravelID,TravelNo,TravelName,UserID,CreateTime,ReMark,TotalMoney,IsChecked,CheckUser,CheckTime,CheckMark,IsOver,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Finance_Travels ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000EB40 File Offset: 0x0000CD40
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Finance_Travels ");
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

		// Token: 0x060000CC RID: 204 RVA: 0x0000EB9C File Offset: 0x0000CD9C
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
				stringBuilder.Append("order by T.TravelID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Finance_Travels T ");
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
