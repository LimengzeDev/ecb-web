using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000091 RID: 145
	public class xy_face
	{
		// Token: 0x06000978 RID: 2424 RVA: 0x0009F338 File Offset: 0x0009D538
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xy_face");
			stringBuilder.Append(" where ");
			stringBuilder.Append(" id = @id  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0009F3AC File Offset: 0x0009D5AC
		public bool Add(xy_face model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_face(");
			stringBuilder.Append("id,userId,faceGroupId,faceUserId,faceUserInfo,faceToken,faceImage,updateTime");
			stringBuilder.Append(") values (");
			stringBuilder.Append("@id,@userId,@faceGroupId,@faceUserId,@faceUserInfo,@faceToken,@faceImage,@updateTime");
			stringBuilder.Append(") ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@faceGroupId", SqlDbType.NVarChar, 128),
				new SqlParameter("@faceUserId", SqlDbType.NVarChar, 128),
				new SqlParameter("@faceUserInfo", SqlDbType.NVarChar, 256),
				new SqlParameter("@faceToken", SqlDbType.NVarChar, 50),
				new SqlParameter("@faceImage", SqlDbType.NVarChar, -1),
				new SqlParameter("@updateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.id;
			array[1].Value = model.userId;
			array[2].Value = model.faceGroupId;
			array[3].Value = model.faceUserId;
			array[4].Value = model.faceUserInfo;
			array[5].Value = model.faceToken;
			array[6].Value = model.faceImage;
			array[7].Value = model.updateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0009F54C File Offset: 0x0009D74C
		public bool Update(xy_face model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_face set ");
			stringBuilder.Append(" id = @id , ");
			stringBuilder.Append(" userId = @userId , ");
			stringBuilder.Append(" faceGroupId = @faceGroupId , ");
			stringBuilder.Append(" faceUserId = @faceUserId , ");
			stringBuilder.Append(" faceUserInfo = @faceUserInfo , ");
			stringBuilder.Append(" faceToken = @faceToken , ");
			stringBuilder.Append(" faceImage = @faceImage , ");
			stringBuilder.Append(" updateTime = @updateTime  ");
			stringBuilder.Append(" where id=@id  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@faceGroupId", SqlDbType.NVarChar, 128),
				new SqlParameter("@faceUserId", SqlDbType.NVarChar, 128),
				new SqlParameter("@faceUserInfo", SqlDbType.NVarChar, 256),
				new SqlParameter("@faceToken", SqlDbType.NVarChar, 50),
				new SqlParameter("@faceImage", SqlDbType.NVarChar, -1),
				new SqlParameter("@updateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.id;
			array[1].Value = model.userId;
			array[2].Value = model.faceGroupId;
			array[3].Value = model.faceUserId;
			array[4].Value = model.faceUserInfo;
			array[5].Value = model.faceToken;
			array[6].Value = model.faceImage;
			array[7].Value = model.updateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0009F728 File Offset: 0x0009D928
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_face ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0009F7A8 File Offset: 0x0009D9A8
		public xy_face GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id, userId, faceGroupId, faceUserId, faceUserInfo, faceToken, faceImage, updateTime  ");
			stringBuilder.Append("  from xy_face ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			xy_face xy_face = new xy_face();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xy_face result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["id"].ToString() != "")
				{
					xy_face.id = new Guid(dataSet.Tables[0].Rows[0]["id"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["userId"].ToString() != "")
				{
					xy_face.userId = new Guid(dataSet.Tables[0].Rows[0]["userId"].ToString());
				}
				xy_face.faceGroupId = dataSet.Tables[0].Rows[0]["faceGroupId"].ToString();
				xy_face.faceUserId = dataSet.Tables[0].Rows[0]["faceUserId"].ToString();
				xy_face.faceUserInfo = dataSet.Tables[0].Rows[0]["faceUserInfo"].ToString();
				xy_face.faceToken = dataSet.Tables[0].Rows[0]["faceToken"].ToString();
				xy_face.faceImage = dataSet.Tables[0].Rows[0]["faceImage"].ToString();
				if (dataSet.Tables[0].Rows[0]["updateTime"].ToString() != "")
				{
					xy_face.updateTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["updateTime"].ToString());
				}
				result = xy_face;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0009FA7C File Offset: 0x0009DC7C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM xy_face ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0009FAE4 File Offset: 0x0009DCE4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM xy_face ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (filedOrder.Trim() != "")
			{
				stringBuilder.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0009FBA8 File Offset: 0x0009DDA8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x0009FBC8 File Offset: 0x0009DDC8
		public xy_face GetModelByCache(Guid id)
		{
			string cacheKey = "xy_faceModel-" + id;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.GetModel(id);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (xy_face)obj;
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x0009FC60 File Offset: 0x0009DE60
		public List<xy_face> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0009FC8C File Offset: 0x0009DE8C
		public List<xy_face> DataTableToList(DataTable dt)
		{
			List<xy_face> list = new List<xy_face>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					xy_face xy_face = new xy_face();
					if (dt.Rows[i]["id"].ToString() != "")
					{
						xy_face.id = new Guid(dt.Rows[i]["id"].ToString());
					}
					if (dt.Rows[i]["userId"].ToString() != "")
					{
						xy_face.userId = new Guid(dt.Rows[i]["userId"].ToString());
					}
					xy_face.faceGroupId = dt.Rows[i]["faceGroupId"].ToString();
					xy_face.faceUserId = dt.Rows[i]["faceUserId"].ToString();
					xy_face.faceUserInfo = dt.Rows[i]["faceUserInfo"].ToString();
					xy_face.faceToken = dt.Rows[i]["faceToken"].ToString();
					xy_face.faceImage = dt.Rows[i]["faceImage"].ToString();
					if (dt.Rows[i]["updateTime"].ToString() != "")
					{
						xy_face.updateTime = DateTime.Parse(dt.Rows[i]["updateTime"].ToString());
					}
					list.Add(xy_face);
				}
			}
			return list;
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0009FE9C File Offset: 0x0009E09C
		public xy_face DataRowToModel(DataRow row)
		{
			xy_face xy_face = new xy_face();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					xy_face.id = new Guid(row["id"].ToString());
				}
				if (row["userId"] != null && row["userId"].ToString() != "")
				{
					xy_face.userId = new Guid(row["userId"].ToString());
				}
				xy_face.faceGroupId = row["faceGroupId"].ToString();
				xy_face.faceUserId = row["faceUserId"].ToString();
				xy_face.faceUserInfo = row["faceUserInfo"].ToString();
				xy_face.faceToken = row["faceToken"].ToString();
				xy_face.faceImage = row["faceImage"].ToString();
				if (row["updateTime"] != null && row["updateTime"].ToString() != "")
				{
					xy_face.updateTime = DateTime.Parse(row["updateTime"].ToString());
				}
			}
			return xy_face;
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x000A0028 File Offset: 0x0009E228
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_face ");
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

		// Token: 0x06000985 RID: 2437 RVA: 0x000A009C File Offset: 0x0009E29C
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from xy_face T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x000A0160 File Offset: 0x0009E360
		public DataSet GetList(int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.NVarChar, 4000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@ShowField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = "xy_face";
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = ShowField;
			array[4].Value = OrderField;
			array[5].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetListByPage", array, "xy_face", 3600, null);
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x000A024C File Offset: 0x0009E44C
		public DataSet GetList(string pkFieldName, int PageSize, int PageIndex, string FieldShow, string strWhere, string orderConditon)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tbName", SqlDbType.NVarChar, 255),
				new SqlParameter("@FieldKey", SqlDbType.NVarChar, 1000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageCurrent", SqlDbType.Int),
				new SqlParameter("@FieldShow", SqlDbType.NVarChar, 1000),
				new SqlParameter("@FieldOrder", SqlDbType.NVarChar, 1000),
				new SqlParameter("@Where", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = "xy_face";
			array[1].Value = ((pkFieldName == "") ? "id" : pkFieldName);
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = FieldShow;
			array[5].Value = orderConditon;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetRecordByPageOrder", array, "xy_face", 3600, null);
		}
	}
}
