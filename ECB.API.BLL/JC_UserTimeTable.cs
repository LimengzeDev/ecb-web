using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200005D RID: 93
	public class JC_UserTimeTable
	{
		// Token: 0x06000645 RID: 1605 RVA: 0x0005EC70 File Offset: 0x0005CE70
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_UserTimeTable_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0005ECD4 File Offset: 0x0005CED4
		public bool Add(JC_UserTimeTable model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class1", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class2", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class3", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class4", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class5", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class6", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class7", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class8", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class9", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class10", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class11", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class12", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeID;
			array[4].Value = model.ClassID;
			array[5].Value = model.UserID;
			array[6].Value = model.StudentCode;
			array[7].Value = model.TermID;
			array[8].Value = model.Weekday;
			array[9].Value = model.Class1;
			array[10].Value = model.Class2;
			array[11].Value = model.Class3;
			array[12].Value = model.Class4;
			array[13].Value = model.Class5;
			array[14].Value = model.Class6;
			array[15].Value = model.Class7;
			array[16].Value = model.Class8;
			array[17].Value = model.Class9;
			array[18].Value = model.Class10;
			array[19].Value = model.Class11;
			array[20].Value = model.Class12;
			array[21].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_UserTimeTable_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0005F044 File Offset: 0x0005D244
		public bool Update(JC_UserTimeTable model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Weekday", SqlDbType.NVarChar, 10),
				new SqlParameter("@Class1", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class2", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class3", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class4", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class5", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class6", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class7", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class8", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class9", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class10", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class11", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Class12", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeID;
			array[4].Value = model.ClassID;
			array[5].Value = model.UserID;
			array[6].Value = model.StudentCode;
			array[7].Value = model.TermID;
			array[8].Value = model.Weekday;
			array[9].Value = model.Class1;
			array[10].Value = model.Class2;
			array[11].Value = model.Class3;
			array[12].Value = model.Class4;
			array[13].Value = model.Class5;
			array[14].Value = model.Class6;
			array[15].Value = model.Class7;
			array[16].Value = model.Class8;
			array[17].Value = model.Class9;
			array[18].Value = model.Class10;
			array[19].Value = model.Class11;
			array[20].Value = model.Class12;
			array[21].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_UserTimeTable_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0005F3B8 File Offset: 0x0005D5B8
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_UserTimeTable_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0005F418 File Offset: 0x0005D618
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_UserTimeTable ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0005F474 File Offset: 0x0005D674
		public JC_UserTimeTable GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT TOP 1 * FROM JC_UserTimeTable WHERE ID=@ID");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_UserTimeTable result;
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

		// Token: 0x0600064B RID: 1611 RVA: 0x0005F518 File Offset: 0x0005D718
		public JC_UserTimeTable DataRowToModel(DataRow row)
		{
			JC_UserTimeTable jc_UserTimeTable = new JC_UserTimeTable();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_UserTimeTable.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_UserTimeTable.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_UserTimeTable.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_UserTimeTable.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_UserTimeTable.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					jc_UserTimeTable.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["StudentCode"] != null)
				{
					jc_UserTimeTable.StudentCode = row["StudentCode"].ToString();
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_UserTimeTable.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["Weekday"] != null)
				{
					jc_UserTimeTable.Weekday = row["Weekday"].ToString();
				}
				if (row["Class1"] != null && row["Class1"].ToString() != "")
				{
					jc_UserTimeTable.Class1 = new Guid(row["Class1"].ToString());
				}
				if (row["Class2"] != null && row["Class2"].ToString() != "")
				{
					jc_UserTimeTable.Class2 = new Guid(row["Class2"].ToString());
				}
				if (row["Class3"] != null && row["Class3"].ToString() != "")
				{
					jc_UserTimeTable.Class3 = new Guid(row["Class3"].ToString());
				}
				if (row["Class4"] != null && row["Class4"].ToString() != "")
				{
					jc_UserTimeTable.Class4 = new Guid(row["Class4"].ToString());
				}
				if (row["Class5"] != null && row["Class5"].ToString() != "")
				{
					jc_UserTimeTable.Class5 = new Guid(row["Class5"].ToString());
				}
				if (row["Class6"] != null && row["Class6"].ToString() != "")
				{
					jc_UserTimeTable.Class6 = new Guid(row["Class6"].ToString());
				}
				if (row["Class7"] != null && row["Class7"].ToString() != "")
				{
					jc_UserTimeTable.Class7 = new Guid(row["Class7"].ToString());
				}
				if (row["Class8"] != null && row["Class8"].ToString() != "")
				{
					jc_UserTimeTable.Class8 = new Guid(row["Class8"].ToString());
				}
				if (row["Class9"] != null && row["Class9"].ToString() != "")
				{
					jc_UserTimeTable.Class9 = new Guid(row["Class9"].ToString());
				}
				if (row["Class10"] != null && row["Class10"].ToString() != "")
				{
					jc_UserTimeTable.Class10 = new Guid(row["Class10"].ToString());
				}
				if (row["Class11"] != null && row["Class11"].ToString() != "")
				{
					jc_UserTimeTable.Class11 = new Guid(row["Class11"].ToString());
				}
				if (row["Class12"] != null && row["Class12"].ToString() != "")
				{
					jc_UserTimeTable.Class12 = new Guid(row["Class12"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					jc_UserTimeTable.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_UserTimeTable;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0005FB90 File Offset: 0x0005DD90
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_UserTimeTable ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0005FBF8 File Offset: 0x0005DDF8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_UserTimeTable ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0005FCA4 File Offset: 0x0005DEA4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_UserTimeTable ");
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

		// Token: 0x0600064F RID: 1615 RVA: 0x0005FD18 File Offset: 0x0005DF18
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
			stringBuilder.Append(")AS Row, T.*  from JC_UserTimeTable T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0005FDDC File Offset: 0x0005DFDC
		public bool Delete(Guid UserID, Guid TermID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_UserTimeTable ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where UserId = '",
				UserID,
				"' and TermId ='",
				TermID,
				"'"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
