using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200002B RID: 43
	public class ecb_place
	{
		// Token: 0x06000305 RID: 773 RVA: 0x00030280 File Offset: 0x0002E480
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_place");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x000302E8 File Offset: 0x0002E4E8
		public int Add(ecb_place model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_place(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,WGSno)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Code,@Name,@ShortName,@Location,@CategoryCode,@MaxNum,@WGSno)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@Code", SqlDbType.NVarChar, 20),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Location", SqlDbType.NVarChar, 50),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4),
				new SqlParameter("@WGSno", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Code;
			array[4].Value = model.Name;
			array[5].Value = model.ShortName;
			array[6].Value = model.Location;
			array[7].Value = model.CategoryCode;
			array[8].Value = model.MaxNum;
			array[8].Value = model.WGSno;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x06000307 RID: 775 RVA: 0x000304C8 File Offset: 0x0002E6C8
		public bool Update(ecb_place model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_place set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Code=@Code,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("ShortName=@ShortName,");
			stringBuilder.Append("Location=@Location,");
			stringBuilder.Append("CategoryCode=@CategoryCode,");
			stringBuilder.Append("MaxNum=@MaxNum,");
			stringBuilder.Append("WGSno=@WGSno");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@Code", SqlDbType.NVarChar, 20),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Location", SqlDbType.NVarChar, 50),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4),
				new SqlParameter("@WGSno", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Code;
			array[3].Value = model.Name;
			array[4].Value = model.ShortName;
			array[5].Value = model.Location;
			array[6].Value = model.CategoryCode;
			array[7].Value = model.MaxNum;
			array[8].Value = model.WGSno;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x000306EC File Offset: 0x0002E8EC
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0003076C File Offset: 0x0002E96C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000307EC File Offset: 0x0002E9EC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_place ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00030848 File Offset: 0x0002EA48
		public ecb_place GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,WGSno from ecb_place ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_place ecb_place = new ecb_place();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_place result;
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

		// Token: 0x0600030C RID: 780 RVA: 0x00030900 File Offset: 0x0002EB00
		public ecb_place DataRowToModel(DataRow row)
		{
			ecb_place ecb_place = new ecb_place();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_place.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_place.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_place.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Code"] != null)
				{
					ecb_place.Code = row["Code"].ToString();
				}
				if (row["Name"] != null)
				{
					ecb_place.Name = row["Name"].ToString();
				}
				if (row["ShortName"] != null)
				{
					ecb_place.ShortName = row["ShortName"].ToString();
				}
				if (row["Location"] != null)
				{
					ecb_place.Location = row["Location"].ToString();
				}
				if (row["CategoryCode"] != null)
				{
					ecb_place.CategoryCode = row["CategoryCode"].ToString();
				}
				if (row["MaxNum"] != null && row["MaxNum"].ToString() != "")
				{
					ecb_place.MaxNum = new int?(int.Parse(row["MaxNum"].ToString()));
				}
				if (row["SortID"] != null && row["SortID"].ToString() != "")
				{
					ecb_place.SortID = int.Parse(row["SortID"].ToString());
				}
				if (row["WGSno"] != null)
				{
					ecb_place.WGSno = row["WGSno"].ToString();
				}
			}
			return ecb_place;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00030BA0 File Offset: 0x0002EDA0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,WGSno ");
			stringBuilder.Append(" FROM ecb_place ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00030C08 File Offset: 0x0002EE08
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,WGSno ");
			stringBuilder.Append(" FROM ecb_place ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00030CB4 File Offset: 0x0002EEB4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_place ");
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

		// Token: 0x06000310 RID: 784 RVA: 0x00030D28 File Offset: 0x0002EF28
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
				stringBuilder.Append("order by T.SortID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_place T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00030DEC File Offset: 0x0002EFEC
		public DataSet GetBindClassList(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @SchoolYear nvarchar(20) ");
			stringBuilder.Append("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1 ");
			stringBuilder.Append("select a.Id id,a.ColumnId,a.ColumnPath,a.Code,a.Name name,a.ShortName,a.Location,a.CategoryCode,a.MaxNum,a.SortID ");
			stringBuilder.Append("FROM ecb_place a left join JC_ClassInfos c on c.PlaceId=a.Id where a.ColumnId=@ColumnId and a.CategoryCode='01' and exists(select * from JC_ClassInfos b where b.PlaceId=a.Id) ");
			stringBuilder.Append("order by c.OrderId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00030E74 File Offset: 0x0002F074
		public DataSet GetFunctionRoomList(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @SchoolYear nvarchar(20) ");
			stringBuilder.Append("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1 ");
			stringBuilder.Append("select a.Id id,a.ColumnId,a.ColumnPath,a.Code,a.Name name,a.ShortName,a.Location,a.CategoryCode,a.MaxNum,a.SortID ");
			stringBuilder.Append("FROM ecb_place a where a.ColumnId=@ColumnId and a.CategoryCode='02' and exists(select * from ecb_FunctionRoom b where b.PlaceId=a.Id) ");
			stringBuilder.Append("order by a.SortID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00030EFC File Offset: 0x0002F0FC
		public DataSet GetLouPaiList(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("declare @SchoolYear nvarchar(20) ");
			stringBuilder.Append("select @SchoolYear=SchoolYear from JC_TermInfos where SchoolColumnId=@ColumnId and IsCurrentTerm=1 ");
			stringBuilder.Append("select a.Id id,a.ColumnId,a.ColumnPath,a.Code,a.Name name,a.ShortName,a.Location,a.CategoryCode,a.MaxNum,a.SortID ");
			stringBuilder.Append("FROM ecb_place a where a.ColumnId=@ColumnId and a.CategoryCode='03' and exists(select * from ecb_loupai_info b where b.PlaceId=a.Id) ");
			stringBuilder.Append("order by a.SortID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
