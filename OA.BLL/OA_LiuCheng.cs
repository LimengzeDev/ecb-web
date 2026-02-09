using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Common;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000043 RID: 67
	public class OA_LiuCheng
	{
		// Token: 0x06000385 RID: 901 RVA: 0x0003B64C File Offset: 0x0003984C
		public bool Exists(int LiuChengID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_LiuCheng");
			stringBuilder.Append(" where LiuChengID=@LiuChengID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LiuChengID", SqlDbType.Int, 4)
			};
			array[0].Value = LiuChengID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0003B6AC File Offset: 0x000398AC
		public int Add(OA_LiuCheng model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_LiuCheng(");
			stringBuilder.Append("LiuChengName,ParentID,SortID,IsRequired,IsDelete,CreateUser,CreateTime,AreaId,AreaPath,LiuChengType,IsOverNode,CheckUsers,UserNames)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@LiuChengName,@ParentID,@SortID,@IsRequired,@IsDelete,@CreateUser,@CreateTime,@AreaId,@AreaPath,@LiuChengType,@IsOverNode,@CheckUsers,@UserNames)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LiuChengName", SqlDbType.VarChar, 50),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@SortID", SqlDbType.Int, 4),
				new SqlParameter("@IsRequired", SqlDbType.Bit, 1),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@LiuChengType", SqlDbType.Int, 4),
				new SqlParameter("@IsOverNode", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUsers", SqlDbType.VarChar, 2000),
				new SqlParameter("@UserNames", SqlDbType.NVarChar, 2000)
			};
			array[0].Value = model.LiuChengName;
			array[1].Value = model.ParentID;
			array[2].Value = model.SortID;
			array[3].Value = model.IsRequired;
			array[4].Value = model.IsDelete;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			array[7].Value = model.AreaId;
			array[8].Value = model.AreaPath;
			array[9].Value = model.LiuChengType;
			array[10].Value = model.IsOverNode;
			array[11].Value = model.CheckUsers;
			array[12].Value = model.UserNames;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0003B8DC File Offset: 0x00039ADC
		public bool Update(OA_LiuCheng model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_LiuCheng set ");
			stringBuilder.Append("LiuChengName=@LiuChengName,");
			stringBuilder.Append("ParentID=@ParentID,");
			stringBuilder.Append("SortID=@SortID,");
			stringBuilder.Append("IsRequired=@IsRequired,");
			stringBuilder.Append("IsDelete=@IsDelete,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath,");
			stringBuilder.Append("LiuChengType=@LiuChengType,");
			stringBuilder.Append("IsOverNode=@IsOverNode,");
			stringBuilder.Append("CheckUsers=@CheckUsers,");
			stringBuilder.Append("UserNames=@UserNames");
			stringBuilder.Append(" where LiuChengID=@LiuChengID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LiuChengName", SqlDbType.VarChar, 50),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@SortID", SqlDbType.Int, 4),
				new SqlParameter("@IsRequired", SqlDbType.Bit, 1),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@LiuChengType", SqlDbType.Int, 4),
				new SqlParameter("@IsOverNode", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUsers", SqlDbType.VarChar, 2000),
				new SqlParameter("@UserNames", SqlDbType.NVarChar, 2000),
				new SqlParameter("@LiuChengID", SqlDbType.Int, 4)
			};
			array[0].Value = model.LiuChengName;
			array[1].Value = model.ParentID;
			array[2].Value = model.SortID;
			array[3].Value = model.IsRequired;
			array[4].Value = model.IsDelete;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			array[7].Value = model.AreaId;
			array[8].Value = model.AreaPath;
			array[9].Value = model.LiuChengType;
			array[10].Value = model.IsOverNode;
			array[11].Value = model.CheckUsers;
			array[12].Value = model.UserNames;
			array[13].Value = model.LiuChengID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0003BBA4 File Offset: 0x00039DA4
		public bool Delete(int LiuChengID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_LiuCheng ");
			stringBuilder.Append(" where LiuChengID=@LiuChengID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LiuChengID", SqlDbType.Int, 4)
			};
			array[0].Value = LiuChengID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0003BC0C File Offset: 0x00039E0C
		public bool DeleteList(string LiuChengIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_LiuCheng ");
			stringBuilder.Append(" where LiuChengID in (" + LiuChengIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0003BC58 File Offset: 0x00039E58
		public OA_LiuCheng GetModel(int LiuChengID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 LiuChengID,LiuChengName,ParentID,SortID,IsRequired,IsDelete,CreateUser,CreateTime,AreaId,AreaPath,LiuChengType,IsOverNode,CheckUsers,UserNames from OA_LiuCheng ");
			stringBuilder.Append(" where LiuChengID=@LiuChengID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LiuChengID", SqlDbType.Int, 4)
			};
			array[0].Value = LiuChengID;
			new OA_LiuCheng();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0003BCF8 File Offset: 0x00039EF8
		public OA_LiuCheng DataRowToModel(DataRow row)
		{
			OA_LiuCheng oa_LiuCheng = new OA_LiuCheng();
			if (row != null)
			{
				if (row["LiuChengID"] != null && row["LiuChengID"].ToString() != "")
				{
					oa_LiuCheng.LiuChengID = int.Parse(row["LiuChengID"].ToString());
				}
				if (row["LiuChengName"] != null)
				{
					oa_LiuCheng.LiuChengName = row["LiuChengName"].ToString();
				}
				if (row["ParentID"] != null && row["ParentID"].ToString() != "")
				{
					oa_LiuCheng.ParentID = new int?(int.Parse(row["ParentID"].ToString()));
				}
				if (row["SortID"] != null && row["SortID"].ToString() != "")
				{
					oa_LiuCheng.SortID = new int?(int.Parse(row["SortID"].ToString()));
				}
				if (row["IsRequired"] != null && row["IsRequired"].ToString() != "")
				{
					if (row["IsRequired"].ToString() == "1" || row["IsRequired"].ToString().ToLower() == "true")
					{
						oa_LiuCheng.IsRequired = true;
					}
					else
					{
						oa_LiuCheng.IsRequired = false;
					}
				}
				if (row["IsDelete"] != null && row["IsDelete"].ToString() != "")
				{
					if (row["IsDelete"].ToString() == "1" || row["IsDelete"].ToString().ToLower() == "true")
					{
						oa_LiuCheng.IsDelete = true;
					}
					else
					{
						oa_LiuCheng.IsDelete = false;
					}
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_LiuCheng.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_LiuCheng.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_LiuCheng.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_LiuCheng.AreaPath = row["AreaPath"].ToString();
				}
				if (row["LiuChengType"] != null && row["LiuChengType"].ToString() != "")
				{
					oa_LiuCheng.LiuChengType = new int?(int.Parse(row["LiuChengType"].ToString()));
				}
				if (row["IsOverNode"] != null && row["IsOverNode"].ToString() != "")
				{
					if (row["IsOverNode"].ToString() == "1" || row["IsOverNode"].ToString().ToLower() == "true")
					{
						oa_LiuCheng.IsOverNode = true;
					}
					else
					{
						oa_LiuCheng.IsOverNode = false;
					}
				}
				if (row["CheckUsers"] != null)
				{
					oa_LiuCheng.CheckUsers = row["CheckUsers"].ToString();
				}
				if (row["UserNames"] != null)
				{
					oa_LiuCheng.UserNames = row["UserNames"].ToString();
				}
			}
			return oa_LiuCheng;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0003C0F8 File Offset: 0x0003A2F8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select LiuChengID,LiuChengName,ParentID,SortID,IsRequired,IsDelete,CreateUser,CreateTime,AreaId,AreaPath,LiuChengType,IsOverNode,CheckUsers,UserNames ");
			stringBuilder.Append(" FROM OA_LiuCheng ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0003C154 File Offset: 0x0003A354
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" LiuChengID,LiuChengName,ParentID,SortID,IsRequired,IsDelete,CreateUser,CreateTime,AreaId,AreaPath,LiuChengType,IsOverNode,CheckUsers,UserNames ");
			stringBuilder.Append(" FROM OA_LiuCheng ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0003C1EC File Offset: 0x0003A3EC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_LiuCheng ");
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

		// Token: 0x0600038F RID: 911 RVA: 0x0003C248 File Offset: 0x0003A448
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
				stringBuilder.Append("order by T.LiuChengID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_LiuCheng T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0003C2FC File Offset: 0x0003A4FC
		public string GetLiuChengType(string typeId)
		{
			string result = "";
			if (typeId != null)
			{
				if (!(typeId == "1"))
				{
					if (typeId == "2")
					{
						result = "全部通过";
					}
				}
				else
				{
					result = "单人通过";
				}
			}
			return result;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0003C340 File Offset: 0x0003A540
		public bool CheckLiuChengUsers(int liuchengId, int nowNode, string userId)
		{
			OA_LiuCheng model = this.GetModel(nowNode);
			return model != null && model.ParentID == liuchengId && model.CheckUsers.Contains(userId);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0003C388 File Offset: 0x0003A588
		public bool CheckLiuChengUsers(int liuchengId, string userId)
		{
			bool result = false;
			foreach (object obj in this.GetList("ParentID=" + liuchengId).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				OA_LiuCheng model = this.GetModel(int.Parse(dataRow["LiuChengID"].ToString()));
				if (model != null && model.ParentID == liuchengId && model.CheckUsers.Contains(userId))
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0003C454 File Offset: 0x0003A654
		public int FindNowNode(int liuchengId, out string receiveUsers)
		{
			int result = 0;
			DataSet list = this.GetList(1, "ParentID=" + liuchengId, "SortID asc");
			if (list.Tables[0].Rows.Count > 0)
			{
				result = int.Parse(list.Tables[0].Rows[0]["LiuChengID"].ToString());
				receiveUsers = list.Tables[0].Rows[0]["CheckUsers"].ToString();
			}
			else
			{
				receiveUsers = "";
			}
			return result;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0003C4F8 File Offset: 0x0003A6F8
		public int FindNextNode(int nowNode, int parentNode)
		{
			int num = 0;
			if (nowNode > 0)
			{
				num = this.GetModel(nowNode).SortID.Value;
			}
			int result = 0;
			DataSet list = this.GetList(1, string.Concat(new object[]
			{
				"ParentID=",
				parentNode,
				" and SortID>",
				num
			}), "SortID asc");
			if (list.Tables[0].Rows.Count > 0)
			{
				result = int.Parse(list.Tables[0].Rows[0]["LiuChengID"].ToString());
			}
			return result;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0003C5AC File Offset: 0x0003A7AC
		public int GetUseCount(string liuChengID)
		{
			return GetRecordByPageOrder.GetCount("OA_GongWen", string.Concat(new string[]
			{
				"LiuChengID in ( select LiuChengID from dbo.OA_LiuCheng where LiuChengID=",
				liuChengID,
				" or ParentID=",
				liuChengID,
				")"
			}));
		}
	}
}
