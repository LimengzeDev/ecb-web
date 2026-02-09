using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200004C RID: 76
	public class OA_Topic_New
	{
		// Token: 0x06000401 RID: 1025 RVA: 0x00041D74 File Offset: 0x0003FF74
		public bool Exists(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Topic_New");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00041DD4 File Offset: 0x0003FFD4
		public int Add(OA_Topic_New model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Topic_New(");
			stringBuilder.Append("Name,Topic_Type,End_Year,OrderID,Role,Is_H,Subject_Name,Fee,Author,AddTime,Topic_Level,CheckState,Topic_Number,CheckTime,FileUrl,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Name,@Topic_Type,@End_Year,@OrderID,@Role,@Is_H,@Subject_Name,@Fee,@Author,@AddTime,@Topic_Level,@CheckState,@Topic_Number,@CheckTime,@FileUrl,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 300),
				new SqlParameter("@Topic_Type", SqlDbType.Int, 4),
				new SqlParameter("@End_Year", SqlDbType.Int, 4),
				new SqlParameter("@OrderID", SqlDbType.Int, 4),
				new SqlParameter("@Role", SqlDbType.NVarChar, 4),
				new SqlParameter("@Is_H", SqlDbType.Bit, 1),
				new SqlParameter("@Subject_Name", SqlDbType.NVarChar, 4),
				new SqlParameter("@Fee", SqlDbType.Decimal, 9),
				new SqlParameter("@Author", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@Topic_Level", SqlDbType.Int, 4),
				new SqlParameter("@CheckState", SqlDbType.NVarChar, 50),
				new SqlParameter("@Topic_Number", SqlDbType.NVarChar, 50),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@FileUrl", SqlDbType.VarChar, 200),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.Name;
			array[1].Value = model.Topic_Type;
			array[2].Value = model.End_Year;
			array[3].Value = model.OrderID;
			array[4].Value = model.Role;
			array[5].Value = model.Is_H;
			array[6].Value = model.Subject_Name;
			array[7].Value = model.Fee;
			array[8].Value = model.Author;
			array[9].Value = model.AddTime;
			array[10].Value = model.Topic_Level;
			array[11].Value = model.CheckState;
			array[12].Value = model.Topic_Number;
			array[13].Value = model.CheckTime;
			array[14].Value = model.FileUrl;
			array[15].Value = model.AreaId;
			array[16].Value = model.AreaPath;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00042088 File Offset: 0x00040288
		public bool Update(OA_Topic_New model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Topic_New set ");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("Topic_Type=@Topic_Type,");
			stringBuilder.Append("End_Year=@End_Year,");
			stringBuilder.Append("OrderID=@OrderID,");
			stringBuilder.Append("Role=@Role,");
			stringBuilder.Append("Is_H=@Is_H,");
			stringBuilder.Append("Subject_Name=@Subject_Name,");
			stringBuilder.Append("Fee=@Fee,");
			stringBuilder.Append("Author=@Author,");
			stringBuilder.Append("AddTime=@AddTime,");
			stringBuilder.Append("Topic_Level=@Topic_Level,");
			stringBuilder.Append("CheckState=@CheckState,");
			stringBuilder.Append("Topic_Number=@Topic_Number,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("FileUrl=@FileUrl,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 300),
				new SqlParameter("@Topic_Type", SqlDbType.Int, 4),
				new SqlParameter("@End_Year", SqlDbType.Int, 4),
				new SqlParameter("@OrderID", SqlDbType.Int, 4),
				new SqlParameter("@Role", SqlDbType.NVarChar, 4),
				new SqlParameter("@Is_H", SqlDbType.Bit, 1),
				new SqlParameter("@Subject_Name", SqlDbType.NVarChar, 4),
				new SqlParameter("@Fee", SqlDbType.Decimal, 9),
				new SqlParameter("@Author", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@Topic_Level", SqlDbType.Int, 4),
				new SqlParameter("@CheckState", SqlDbType.NVarChar, 50),
				new SqlParameter("@Topic_Number", SqlDbType.NVarChar, 50),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@FileUrl", SqlDbType.VarChar, 200),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = model.Name;
			array[1].Value = model.Topic_Type;
			array[2].Value = model.End_Year;
			array[3].Value = model.OrderID;
			array[4].Value = model.Role;
			array[5].Value = model.Is_H;
			array[6].Value = model.Subject_Name;
			array[7].Value = model.Fee;
			array[8].Value = model.Author;
			array[9].Value = model.AddTime;
			array[10].Value = model.Topic_Level;
			array[11].Value = model.CheckState;
			array[12].Value = model.Topic_Number;
			array[13].Value = model.CheckTime;
			array[14].Value = model.FileUrl;
			array[15].Value = model.AreaId;
			array[16].Value = model.AreaPath;
			array[17].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00042404 File Offset: 0x00040604
		public bool Delete(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Topic_New ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0004246C File Offset: 0x0004066C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Topic_New ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x000424B8 File Offset: 0x000406B8
		public OA_Topic_New GetModel(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,Name,Topic_Type,End_Year,OrderID,Role,Is_H,Subject_Name,Fee,Author,AddTime,Topic_Level,CheckState,Topic_Number,CheckTime,FileUrl,AreaId,AreaPath from OA_Topic_New ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			new OA_Topic_New();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00042558 File Offset: 0x00040758
		public OA_Topic_New DataRowToModel(DataRow row)
		{
			OA_Topic_New oa_Topic_New = new OA_Topic_New();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					oa_Topic_New.ID = int.Parse(row["ID"].ToString());
				}
				if (row["Name"] != null)
				{
					oa_Topic_New.Name = row["Name"].ToString();
				}
				if (row["Topic_Type"] != null && row["Topic_Type"].ToString() != "")
				{
					oa_Topic_New.Topic_Type = int.Parse(row["Topic_Type"].ToString());
				}
				if (row["End_Year"] != null && row["End_Year"].ToString() != "")
				{
					oa_Topic_New.End_Year = int.Parse(row["End_Year"].ToString());
				}
				if (row["OrderID"] != null && row["OrderID"].ToString() != "")
				{
					oa_Topic_New.OrderID = int.Parse(row["OrderID"].ToString());
				}
				if (row["Role"] != null)
				{
					oa_Topic_New.Role = row["Role"].ToString();
				}
				if (row["Is_H"] != null && row["Is_H"].ToString() != "")
				{
					if (row["Is_H"].ToString() == "1" || row["Is_H"].ToString().ToLower() == "true")
					{
						oa_Topic_New.Is_H = true;
					}
					else
					{
						oa_Topic_New.Is_H = false;
					}
				}
				if (row["Subject_Name"] != null)
				{
					oa_Topic_New.Subject_Name = row["Subject_Name"].ToString();
				}
				if (row["Fee"] != null && row["Fee"].ToString() != "")
				{
					oa_Topic_New.Fee = decimal.Parse(row["Fee"].ToString());
				}
				if (row["Author"] != null && row["Author"].ToString() != "")
				{
					oa_Topic_New.Author = new Guid(row["Author"].ToString());
				}
				if (row["AddTime"] != null && row["AddTime"].ToString() != "")
				{
					oa_Topic_New.AddTime = new DateTime?(DateTime.Parse(row["AddTime"].ToString()));
				}
				if (row["Topic_Level"] != null && row["Topic_Level"].ToString() != "")
				{
					oa_Topic_New.Topic_Level = new int?(int.Parse(row["Topic_Level"].ToString()));
				}
				if (row["CheckState"] != null)
				{
					oa_Topic_New.CheckState = row["CheckState"].ToString();
				}
				if (row["Topic_Number"] != null)
				{
					oa_Topic_New.Topic_Number = row["Topic_Number"].ToString();
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_Topic_New.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["FileUrl"] != null)
				{
					oa_Topic_New.FileUrl = row["FileUrl"].ToString();
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_Topic_New.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_Topic_New.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_Topic_New;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0004299C File Offset: 0x00040B9C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,Name,Topic_Type,End_Year,OrderID,Role,Is_H,Subject_Name,Fee,Author,AddTime,Topic_Level,CheckState,Topic_Number,CheckTime,FileUrl,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Topic_New ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000429F8 File Offset: 0x00040BF8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,Name,Topic_Type,End_Year,OrderID,Role,Is_H,Subject_Name,Fee,Author,AddTime,Topic_Level,CheckState,Topic_Number,CheckTime,FileUrl,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Topic_New ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00042A90 File Offset: 0x00040C90
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Topic_New ");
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

		// Token: 0x0600040B RID: 1035 RVA: 0x00042AEC File Offset: 0x00040CEC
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
			stringBuilder.Append(")AS Row, T.*  from OA_Topic_New T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00042BA0 File Offset: 0x00040DA0
		public bool Check(string cType, string idArray)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (cType == "1")
			{
				stringBuilder.Append("update OA_Topic_New set CheckState='已审核' , checkTime=getdate() where ID in (" + idArray + ")");
			}
			else
			{
				stringBuilder.Append("update OA_Topic_New set CheckState='待审核' , checkTime=null where ID in (" + idArray + ")");
			}
			SqlParameter[] cmdParms = new SqlParameter[0];
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), cmdParms, null);
			return num > 0;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00042C0C File Offset: 0x00040E0C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}
	}
}
