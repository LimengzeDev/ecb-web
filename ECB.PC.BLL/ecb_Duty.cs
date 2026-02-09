using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using Newtonsoft.Json;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000014 RID: 20
	public class ecb_Duty
	{
		// Token: 0x060000F7 RID: 247 RVA: 0x000107D0 File Offset: 0x0000E9D0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Duty");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00010834 File Offset: 0x0000EA34
		public bool Add(ecb_Duty model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Duty(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,DutyDate,ItemId,Mark,Status,TermId,LastEditor,LastEditTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeId,@ClassId,@StudentId,@DutyDate,@ItemId,@Mark,@Status,@TermId,@LastEditor,@LastEditTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyDate", SqlDbType.Date, 3),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Mark", SqlDbType.NVarChar, 255),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.StudentId;
			array[6].Value = model.DutyDate;
			array[7].Value = model.ItemId;
			array[8].Value = model.Mark;
			array[9].Value = model.Status;
			array[10].Value = model.TermId;
			array[11].Value = model.LastEditor;
			array[12].Value = model.LastEditTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00010A80 File Offset: 0x0000EC80
		public bool Update(ecb_Duty model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Duty set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("DutyDate=@DutyDate,");
			stringBuilder.Append("ItemId=@ItemId,");
			stringBuilder.Append("Mark=@Mark,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyDate", SqlDbType.Date, 3),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Mark", SqlDbType.NVarChar, 255),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.StudentId;
			array[5].Value = model.DutyDate;
			array[6].Value = model.ItemId;
			array[7].Value = model.Mark;
			array[8].Value = model.Status;
			array[9].Value = model.TermId;
			array[10].Value = model.LastEditor;
			array[11].Value = model.LastEditTime;
			array[12].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00010D48 File Offset: 0x0000EF48
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Duty ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00010DC0 File Offset: 0x0000EFC0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Duty ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00010E18 File Offset: 0x0000F018
		public ecb_Duty GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,DutyDate,ItemId,Mark,Status,TermId,LastEditor,LastEditTime from ecb_Duty ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_Duty ecb_Duty = new ecb_Duty();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Duty result;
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

		// Token: 0x060000FD RID: 253 RVA: 0x00010EC8 File Offset: 0x0000F0C8
		public ecb_Duty DataRowToModel(DataRow row)
		{
			ecb_Duty ecb_Duty = new ecb_Duty();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_Duty.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_Duty.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_Duty.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag5)
				{
					ecb_Duty.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag6 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag6)
				{
					ecb_Duty.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag7 = row["StudentId"] != null && row["StudentId"].ToString() != "";
				if (flag7)
				{
					ecb_Duty.StudentId = new Guid(row["StudentId"].ToString());
				}
				bool flag8 = row["DutyDate"] != null && row["DutyDate"].ToString() != "";
				if (flag8)
				{
					ecb_Duty.DutyDate = DateTime.Parse(row["DutyDate"].ToString());
				}
				bool flag9 = row["ItemId"] != null && row["ItemId"].ToString() != "";
				if (flag9)
				{
					ecb_Duty.ItemId = new Guid(row["ItemId"].ToString());
				}
				bool flag10 = row["Mark"] != null;
				if (flag10)
				{
					ecb_Duty.Mark = row["Mark"].ToString();
				}
				bool flag11 = row["Status"] != null && row["Status"].ToString() != "";
				if (flag11)
				{
					ecb_Duty.Status = new int?(int.Parse(row["Status"].ToString()));
				}
				bool flag12 = row["TermId"] != null && row["TermId"].ToString() != "";
				if (flag12)
				{
					ecb_Duty.TermId = new Guid(row["TermId"].ToString());
				}
				bool flag13 = row["LastEditor"] != null && row["LastEditor"].ToString() != "";
				if (flag13)
				{
					ecb_Duty.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				bool flag14 = row["LastEditTime"] != null && row["LastEditTime"].ToString() != "";
				if (flag14)
				{
					ecb_Duty.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
			}
			return ecb_Duty;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000112AC File Offset: 0x0000F4AC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,DutyDate,ItemId,Mark,Status,TermId,LastEditor,LastEditTime ");
			stringBuilder.Append(" FROM ecb_Duty ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00011310 File Offset: 0x0000F510
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,ClassId,StudentId,DutyDate,ItemId,Mark,Status,TermId,LastEditor,LastEditTime ");
			stringBuilder.Append(" FROM ecb_Duty ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000113B4 File Offset: 0x0000F5B4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Duty ");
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

		// Token: 0x06000101 RID: 257 RVA: 0x00011424 File Offset: 0x0000F624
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
			stringBuilder.Append(")AS Row, T.*  from ecb_Duty T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000114F0 File Offset: 0x0000F6F0
		public string[] GetselUser(DateTime Time, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT b.StudentName,b.ID,b.UserName FROM dbo.ecb_Duty a LEFT JOIN dbo.JC_StudentInfos b ON a.StudentId=b.ID  ");
			stringBuilder.Append("  where DutyDate=@DutyDate and a.ClassId=@ClassId  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyDate", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Time;
			array[1].Value = ClassId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			string[] array2 = new string[]
			{
				"",
				""
			};
			List<selUser> list = new List<selUser>();
			List<string> list2 = new List<string>();
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			if (flag)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					bool flag2 = dataRow["StudentName"] != null && !string.IsNullOrEmpty(dataRow["StudentName"].ToString());
					if (flag2)
					{
						list2.Add(dataRow["StudentName"].ToString());
						list.Add(new selUser
						{
							Name = dataRow["StudentName"].ToString(),
							UserName = dataRow["UserName"].ToString(),
							UserId = dataRow["ID"].ToString()
						});
					}
				}
				array2[0] = string.Join(",", list2);
				array2[1] = JsonConvert.SerializeObject(list, new JsonSerializerSettings
				{
					NullValueHandling = NullValueHandling.Ignore
				}).TrimStart(new char[]
				{
					'['
				}).TrimEnd(new char[]
				{
					']'
				}) + ",";
			}
			return array2;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00011718 File Offset: 0x0000F918
		public ecb_Duty GetModel(DateTime Time, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ecb_Duty ");
			stringBuilder.Append(" where DutyDate=@DutyDate and  ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyDate", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Time;
			array[1].Value = ClassId;
			ecb_Duty ecb_Duty = new ecb_Duty();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Duty result;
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

		// Token: 0x06000104 RID: 260 RVA: 0x000117E8 File Offset: 0x0000F9E8
		public DataSet GetList(string tblName, int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField, string[] ConnStr = null)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.NVarChar, -1),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@ShowField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, -1)
			};
			array[0].Value = tblName;
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = ShowField;
			array[4].Value = OrderField;
			array[5].Value = strWhere;
			string storedProcName = "UP_GetListByPage_Distinct";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, tblName, 3600, ConnStr);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000118C4 File Offset: 0x0000FAC4
		public DataSet GetList(DateTime Time, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT b.StudentName,b.ID,b.UserName FROM dbo.ecb_Duty a LEFT JOIN dbo.JC_StudentInfos b ON a.StudentId=b.ID  ");
			stringBuilder.Append("  where DutyDate=@DutyDate and a.ClassId=@ClassId AND Status='1'  Order BY StudentName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyDate", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Time;
			array[1].Value = ClassId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00011948 File Offset: 0x0000FB48
		public int GetRecordCount(string bieName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Duty " + bieName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			bool flag2 = dataSet == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(dataSet.Tables[0].Rows.Count);
			}
			return result;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000119D4 File Offset: 0x0000FBD4
		public bool Delete(Guid TermId, Guid ClassId, int Status, string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Duty ");
			stringBuilder.Append(" where TermId=@TermId and ClassId=@ClassId AND Status=@Status AND " + where);
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Status", SqlDbType.Int, 4)
			};
			array[0].Value = TermId;
			array[1].Value = ClassId;
			array[2].Value = Status;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00011A90 File Offset: 0x0000FC90
		public bool Delete(DateTime DutyDate, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Duty ");
			stringBuilder.Append(" where DutyDate=@DutyDate and ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyDate", SqlDbType.Date, 3),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyDate;
			array[1].Value = ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00011B28 File Offset: 0x0000FD28
		public DataSet GetList(string fieName, string tabName, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			stringBuilder.Append(" " + fieName);
			stringBuilder.Append(" FROM  " + tabName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00011BB8 File Offset: 0x0000FDB8
		public bool Update(DateTime DutyDate, Guid ClassId, Guid studentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Duty set StudentId=@studentId ");
			stringBuilder.Append(" where DutyDate=@DutyDate and ClassId=@ClassId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyDate", SqlDbType.Date, 3),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@studentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyDate;
			array[1].Value = ClassId;
			array[2].Value = studentId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00011C70 File Offset: 0x0000FE70
		public int GetRecordCountByTab(string tabName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM " + tabName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			bool flag2 = dataSet == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(dataSet.Tables[0].Rows.Count);
			}
			return result;
		}
	}
}
