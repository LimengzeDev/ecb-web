using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000033 RID: 51
	public class JC_StudentScoreCustom : IJC_StudentScoreCustom
	{
		// Token: 0x060002B7 RID: 695 RVA: 0x0002DC34 File Offset: 0x0002BE34
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_StudentScoreCustom_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0002DC98 File Offset: 0x0002BE98
		public bool Add(JC_StudentScoreCustom model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TestName", SqlDbType.NVarChar, 100),
				new SqlParameter("@TestScore", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditByUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPush", SqlDbType.Bit, 1),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.TestName;
			array[4].Value = model.TestScore;
			array[5].Value = model.CreatDate;
			array[6].Value = model.CreatorUserId;
			array[7].Value = model.LastEditDate;
			array[8].Value = model.LastEditByUserId;
			array[9].Value = model.IsPush;
			array[10].Value = model.GradeID;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_StudentScoreCustom_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0002DE58 File Offset: 0x0002C058
		public bool Update(JC_StudentScoreCustom model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TestName", SqlDbType.NVarChar, 100),
				new SqlParameter("@TestScore", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreatDate", SqlDbType.DateTime),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditByUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPush", SqlDbType.Bit, 1),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.TestName;
			array[4].Value = model.TestScore;
			array[5].Value = model.CreatDate;
			array[6].Value = model.CreatorUserId;
			array[7].Value = model.LastEditDate;
			array[8].Value = model.LastEditByUserId;
			array[9].Value = model.IsPush;
			array[10].Value = model.GradeID;
			DbHelperSQL.RunProcedure("UP_JC_StudentScoreCustom_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0002E01C File Offset: 0x0002C21C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_StudentScoreCustom_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0002E07C File Offset: 0x0002C27C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StudentScoreCustom ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0002E0D8 File Offset: 0x0002C2D8
		public JC_StudentScoreCustom GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_StudentScoreCustom jc_StudentScoreCustom = new JC_StudentScoreCustom();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_StudentScoreCustom_GetModel", array, "ds", null);
			JC_StudentScoreCustom result;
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

		// Token: 0x060002BD RID: 701 RVA: 0x0002E174 File Offset: 0x0002C374
		public JC_StudentScoreCustom DataRowToModel(DataRow row)
		{
			JC_StudentScoreCustom jc_StudentScoreCustom = new JC_StudentScoreCustom();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_StudentScoreCustom.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_StudentScoreCustom.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_StudentScoreCustom.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["TestName"] != null)
				{
					jc_StudentScoreCustom.TestName = row["TestName"].ToString();
				}
				if (row["TestScore"] != null)
				{
					jc_StudentScoreCustom.TestScore = row["TestScore"].ToString();
				}
				if (row["CreatDate"] != null && row["CreatDate"].ToString() != "")
				{
					jc_StudentScoreCustom.CreatDate = new DateTime?(DateTime.Parse(row["CreatDate"].ToString()));
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					jc_StudentScoreCustom.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_StudentScoreCustom.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditByUserId"] != null && row["LastEditByUserId"].ToString() != "")
				{
					jc_StudentScoreCustom.LastEditByUserId = new Guid(row["LastEditByUserId"].ToString());
				}
				if (row["IsPush"] != null && row["IsPush"].ToString() != "")
				{
					if (row["IsPush"].ToString() == "1" || row["IsPush"].ToString().ToLower() == "true")
					{
						jc_StudentScoreCustom.IsPush = true;
					}
					else
					{
						jc_StudentScoreCustom.IsPush = false;
					}
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_StudentScoreCustom.GradeID = new Guid(row["GradeID"].ToString());
				}
			}
			return jc_StudentScoreCustom;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0002E4EC File Offset: 0x0002C6EC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_StudentScoreCustom ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0002E554 File Offset: 0x0002C754
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_StudentScoreCustom ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0002E600 File Offset: 0x0002C800
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_StudentScoreCustom ");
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

		// Token: 0x060002C1 RID: 705 RVA: 0x0002E674 File Offset: 0x0002C874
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
			stringBuilder.Append(")AS Row, T.*  from JC_StudentScoreCustom T ");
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
