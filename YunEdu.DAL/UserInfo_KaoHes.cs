using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000037 RID: 55
	public class UserInfo_KaoHes
	{
		// Token: 0x060002C4 RID: 708 RVA: 0x00041C10 File Offset: 0x00040C10
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("KaoHeId", "UserInfo_KaoHes");
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00041C34 File Offset: 0x00040C34
		public bool Exists(int KaoHeId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@KaoHeId", SqlDbType.Int, 4)
			};
			array[0].Value = KaoHeId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UserInfo_KaoHes_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00041C94 File Offset: 0x00040C94
		public int Add(UserInfo_KaoHes model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@KaoHeId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Year", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Result", SqlDbType.VarChar, 50),
				new SqlParameter("@ResultSummary", SqlDbType.VarChar, 2000),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 200),
				new SqlParameter("@PersonSummary", SqlDbType.VarChar, 200),
				new SqlParameter("@SumScore", SqlDbType.Int, 4),
				new SqlParameter("@IsSubmit", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassedDate", SqlDbType.DateTime),
				new SqlParameter("@SubmitDate", SqlDbType.DateTime)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.UserId;
			array[2].Value = model.Year;
			array[3].Value = model.CreateDate;
			array[4].Value = model.Result;
			array[5].Value = model.ResultSummary;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.PersonSummary;
			array[9].Value = model.SumScore;
			array[10].Value = model.IsSubmit;
			array[11].Value = model.IsPassed;
			array[12].Value = model.PassedDate;
			array[13].Value = model.SubmitDate;
			int num;
			DbHelperSQL.RunProcedure("UserInfo_KaoHes_ADD", array, out num, null);
			return (int)array[0].Value;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00041EB4 File Offset: 0x00040EB4
		public bool Update(UserInfo_KaoHes model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@KaoHeId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Year", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Result", SqlDbType.VarChar, 50),
				new SqlParameter("@ResultSummary", SqlDbType.VarChar, 2000),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 200),
				new SqlParameter("@PersonSummary", SqlDbType.VarChar, 200),
				new SqlParameter("@SumScore", SqlDbType.Int, 4),
				new SqlParameter("@IsSubmit", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassedDate", SqlDbType.DateTime),
				new SqlParameter("@SubmitDate", SqlDbType.DateTime)
			};
			array[0].Value = model.KaoHeId;
			array[1].Value = model.UserId;
			array[2].Value = model.Year;
			array[3].Value = model.CreateDate;
			array[4].Value = model.Result;
			array[5].Value = model.ResultSummary;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.PersonSummary;
			array[9].Value = model.SumScore;
			array[10].Value = model.IsSubmit;
			array[11].Value = model.IsPassed;
			array[12].Value = model.PassedDate;
			array[13].Value = model.SubmitDate;
			DbHelperSQL.RunProcedure("UserInfo_KaoHes_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000420E8 File Offset: 0x000410E8
		public bool Delete(int KaoHeId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@KaoHeId", SqlDbType.Int, 4)
			};
			array[0].Value = KaoHeId;
			DbHelperSQL.RunProcedure("UserInfo_KaoHes_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00042148 File Offset: 0x00041148
		public bool DeleteList(string KaoHeIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserInfo_KaoHes ");
			stringBuilder.Append(" where KaoHeId in (" + KaoHeIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x000421A4 File Offset: 0x000411A4
		public UserInfo_KaoHes GetModel(int KaoHeId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@KaoHeId", SqlDbType.Int, 4)
			};
			array[0].Value = KaoHeId;
			UserInfo_KaoHes userInfo_KaoHes = new UserInfo_KaoHes();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfo_KaoHes_GetModel", array, "ds", null);
			UserInfo_KaoHes result;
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

		// Token: 0x060002CB RID: 715 RVA: 0x00042240 File Offset: 0x00041240
		public UserInfo_KaoHes DataRowToModel(DataRow row)
		{
			UserInfo_KaoHes userInfo_KaoHes = new UserInfo_KaoHes();
			if (row != null)
			{
				if (row["KaoHeId"] != null && row["KaoHeId"].ToString() != "")
				{
					userInfo_KaoHes.KaoHeId = int.Parse(row["KaoHeId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					userInfo_KaoHes.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["Year"] != null && row["Year"].ToString() != "")
				{
					userInfo_KaoHes.Year = new int?(int.Parse(row["Year"].ToString()));
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					userInfo_KaoHes.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["Result"] != null)
				{
					userInfo_KaoHes.Result = row["Result"].ToString();
				}
				if (row["ResultSummary"] != null)
				{
					userInfo_KaoHes.ResultSummary = row["ResultSummary"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					userInfo_KaoHes.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					userInfo_KaoHes.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["PersonSummary"] != null)
				{
					userInfo_KaoHes.PersonSummary = row["PersonSummary"].ToString();
				}
				if (row["SumScore"] != null && row["SumScore"].ToString() != "")
				{
					userInfo_KaoHes.SumScore = new int?(int.Parse(row["SumScore"].ToString()));
				}
				if (row["IsSubmit"] != null && row["IsSubmit"].ToString() != "")
				{
					if (row["IsSubmit"].ToString() == "1" || row["IsSubmit"].ToString().ToLower() == "true")
					{
						userInfo_KaoHes.IsSubmit = true;
					}
					else
					{
						userInfo_KaoHes.IsSubmit = false;
					}
				}
				if (row["IsPassed"] != null && row["IsPassed"].ToString() != "")
				{
					if (row["IsPassed"].ToString() == "1" || row["IsPassed"].ToString().ToLower() == "true")
					{
						userInfo_KaoHes.IsPassed = true;
					}
					else
					{
						userInfo_KaoHes.IsPassed = false;
					}
				}
				if (row["PassedDate"] != null && row["PassedDate"].ToString() != "")
				{
					userInfo_KaoHes.PassedDate = new DateTime?(DateTime.Parse(row["PassedDate"].ToString()));
				}
				if (row["SubmitDate"] != null && row["SubmitDate"].ToString() != "")
				{
					userInfo_KaoHes.SubmitDate = new DateTime?(DateTime.Parse(row["SubmitDate"].ToString()));
				}
			}
			return userInfo_KaoHes;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x000426D0 File Offset: 0x000416D0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select KaoHeId,UserId,Year,CreateDate,Result,ResultSummary,ColumnId,ColumnPath,PersonSummary,SumScore,IsSubmit,IsPassed,PassedDate,SubmitDate ");
			stringBuilder.Append(" FROM UserInfo_KaoHes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00042738 File Offset: 0x00041738
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" KaoHeId,UserId,Year,CreateDate,Result,ResultSummary,ColumnId,ColumnPath,PersonSummary,SumScore,IsSubmit,IsPassed,PassedDate,SubmitDate ");
			stringBuilder.Append(" FROM UserInfo_KaoHes ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000427E4 File Offset: 0x000417E4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM UserInfo_KaoHes ");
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

		// Token: 0x060002CF RID: 719 RVA: 0x00042858 File Offset: 0x00041858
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
				stringBuilder.Append("order by T.KaoHeId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from UserInfo_KaoHes T ");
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
