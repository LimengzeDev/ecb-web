using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x02000018 RID: 24
	public class ecb_Modules
	{
		// Token: 0x060000FB RID: 251 RVA: 0x0000E6CC File Offset: 0x0000C8CC
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ColumnId", "ecb_Modules");
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000E6F0 File Offset: 0x0000C8F0
		public bool Exists(int ColumnId, string ModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Modules");
			stringBuilder.Append(" where ColumnId=@ColumnId and ModuleId=@ModuleId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ColumnId;
			array[1].Value = ModuleId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000E770 File Offset: 0x0000C970
		public bool Add(ecb_Modules model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n                declare @SortId as int\r\n                Declare @Err As INT\r\n                DECLARE @ParentModulePath AS NVARCHAR(255)\r\n                Set @Err=0\r\n                Begin Tran\r\n                   if @ParentModuleId=0\r\n                     begin\r\n                       --排序\r\n\t\t                Select @SortId = Max(SortId) From ecb_Modules Where ColumnId=@ColumnId\r\n\t\t                IF @SortId Is Not Null\r\n\t\t\t                Set @SortId = @SortId + 1\r\n\t\t                Else --如果没有查询到记录，说明这是第一条记录\r\n\t\t\t                Set @SortId = 1\r\n                     end\r\n                   else\r\n                     begin\r\n                       --获取同父节点下的最大序号\r\n                        SELECT @ParentModulePath=am.ModulePath FROM ecb_Modules am WHERE am.ColumnId=@ColumnId AND am.ModuleId=@ParentModuleId\r\n\t                    Select @SortId = Max(SortId) From ecb_Modules Where ColumnId=@ColumnId AND ModulePath LIKE @ParentModulePath+'%'\r\n                        AND ColumnId=@ColumnId\r\n\t                    IF @SortId is null\r\n\t                      begin\r\n\t                         Select @SortId = SortId From ecb_Modules Where ColumnId=@ColumnId AND ModuleId = @ParentModuleId\r\n                            AND ColumnId=@ColumnId\r\n\t                      end\r\n\t                    IF @SortId Is Not Null --如果序号存在，那么将该序号后的所有序号都加1\r\n\t\t                  Begin \r\n\t\t\t                --更新当前要插入节点后所有节点的序号\r\n\t\t\t                Update [ecb_Modules] Set SortId = SortId +1 Where ColumnId=@ColumnId AND SortId>@SortId\r\n\t\t\t                --同父节点下的最大序号加上1，构成自己的序号\r\n\t\t\t                Set @SortId = @SortId + 1\r\n\t                      End\r\n\t                     else\r\n\t                      begin\r\n\t                        set @Err=1\r\n\t                        goto theEnd\r\n\t                      end\r\n                     end\r\n \r\n\t                INSERT INTO ecb_Modules(\r\n\t                ColumnId,ModuleId,ModuleName,ModuleUrl,InterfaceName,InterfaceUrl,ParentModuleId,ModulePath,ModuleDepth,SortId,LastEditDate,LastEditBy,ModuleType,ModuleDescripion\r\n\t                )VALUES(\r\n\t                @ColumnId,@ModuleId,@ModuleName,@ModuleUrl,@InterfaceName,@InterfaceUrl,@ParentModuleId,@ModulePath,@ModuleDepth,@SortId,@LastEditDate,@LastEditBy,@ModuleType,@ModuleDescripion\r\n\t                )\r\n\t                IF @@Error<>0 \r\n\t                Begin\r\n\t\t                Set @Err=3\r\n\t\t                Goto theEnd\r\n\t                End\r\n\t\t                theEnd:\r\n                IF @Err=0\r\n\t                Begin\r\n\t\t                Commit Tran\r\n\t                End\r\n                Else\r\n\t                Begin\r\n\t\t                Rollback Tran\r\n\t                End\r\n                ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@InterfaceName", SqlDbType.NVarChar, 50),
				new SqlParameter("@InterfaceUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModulePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModuleDepth", SqlDbType.Int, 4),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4),
				new SqlParameter("@ModuleDescripion", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ModuleId;
			array[2].Value = model.ModuleName;
			array[3].Value = model.ModuleUrl;
			array[4].Value = model.InterfaceName;
			array[5].Value = model.InterfaceUrl;
			array[6].Value = model.ParentModuleId;
			array[7].Value = model.ModulePath;
			array[8].Value = model.ModuleDepth;
			array[9].Value = model.LastEditDate;
			array[10].Value = model.LastEditBy;
			array[11].Value = model.ModuleType;
			array[12].Value = model.ModuleDescripion;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000E994 File Offset: 0x0000CB94
		public bool Update(ecb_Modules model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Modules set ");
			stringBuilder.Append("ModuleName=@ModuleName,");
			stringBuilder.Append("ModuleUrl=@ModuleUrl,");
			stringBuilder.Append("InterfaceName=@InterfaceName,");
			stringBuilder.Append("InterfaceUrl=@InterfaceUrl,");
			stringBuilder.Append("ParentModuleId=@ParentModuleId,");
			stringBuilder.Append("ModulePath=@ModulePath,");
			stringBuilder.Append("ModuleDepth=@ModuleDepth,");
			stringBuilder.Append("SortId=@SortId,");
			stringBuilder.Append("LastEditDate=@LastEditDate,");
			stringBuilder.Append("LastEditBy=@LastEditBy,");
			stringBuilder.Append("ModuleType=@ModuleType,");
			stringBuilder.Append("ModuleDescripion=@ModuleDescripion");
			stringBuilder.Append(" where ColumnId=@ColumnId and ModuleId=@ModuleId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@InterfaceName", SqlDbType.NVarChar, 50),
				new SqlParameter("@InterfaceUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModulePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModuleDepth", SqlDbType.Int, 4),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4),
				new SqlParameter("@ModuleDescripion", SqlDbType.NVarChar, 255),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ModuleName;
			array[1].Value = model.ModuleUrl;
			array[2].Value = model.InterfaceName;
			array[3].Value = model.InterfaceUrl;
			array[4].Value = model.ParentModuleId;
			array[5].Value = model.ModulePath;
			array[6].Value = model.ModuleDepth;
			array[7].Value = model.SortId;
			array[8].Value = model.LastEditDate;
			array[9].Value = model.LastEditBy;
			array[10].Value = model.ModuleType;
			array[11].Value = model.ModuleDescripion;
			array[12].Value = model.ColumnId;
			array[13].Value = model.ModuleId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000EC7C File Offset: 0x0000CE7C
		public bool Delete(int ColumnId, string ModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Modules ");
			stringBuilder.Append(" where ColumnId=@ColumnId and ModuleId=@ModuleId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ColumnId;
			array[1].Value = ModuleId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000ED14 File Offset: 0x0000CF14
		public ecb_Modules GetModel(int ColumnId, string ModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ColumnId,ModuleId,ModuleName,ModuleUrl,InterfaceName,InterfaceUrl,ParentModuleId,ModulePath,ModuleDepth,SortId,LastEditDate,LastEditBy,ModuleType,ModuleDescripion from ecb_Modules ");
			stringBuilder.Append(" where ColumnId=@ColumnId and ModuleId=@ModuleId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ColumnId;
			array[1].Value = ModuleId;
			ecb_Modules ecb_Modules = new ecb_Modules();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_Modules result;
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

		// Token: 0x06000101 RID: 257 RVA: 0x0000EDE8 File Offset: 0x0000CFE8
		public ecb_Modules DataRowToModel(DataRow row)
		{
			ecb_Modules ecb_Modules = new ecb_Modules();
			if (row != null)
			{
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_Modules.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ModuleId"] != null)
				{
					ecb_Modules.ModuleId = row["ModuleId"].ToString();
				}
				if (row["ModuleName"] != null)
				{
					ecb_Modules.ModuleName = row["ModuleName"].ToString();
				}
				if (row["ModuleUrl"] != null)
				{
					ecb_Modules.ModuleUrl = row["ModuleUrl"].ToString();
				}
				if (row["InterfaceName"] != null)
				{
					ecb_Modules.InterfaceName = row["InterfaceName"].ToString();
				}
				if (row["InterfaceUrl"] != null)
				{
					ecb_Modules.InterfaceUrl = row["InterfaceUrl"].ToString();
				}
				if (row["ParentModuleId"] != null)
				{
					ecb_Modules.ParentModuleId = row["ParentModuleId"].ToString();
				}
				if (row["ModulePath"] != null)
				{
					ecb_Modules.ModulePath = row["ModulePath"].ToString();
				}
				if (row["ModuleDepth"] != null && row["ModuleDepth"].ToString() != "")
				{
					ecb_Modules.ModuleDepth = new int?(int.Parse(row["ModuleDepth"].ToString()));
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					ecb_Modules.SortId = new int?(int.Parse(row["SortId"].ToString()));
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					ecb_Modules.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					ecb_Modules.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["ModuleType"] != null && row["ModuleType"].ToString() != "")
				{
					ecb_Modules.ModuleType = new int?(int.Parse(row["ModuleType"].ToString()));
				}
				if (row["ModuleDescripion"] != null)
				{
					ecb_Modules.ModuleDescripion = row["ModuleDescripion"].ToString();
				}
			}
			return ecb_Modules;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000F15C File Offset: 0x0000D35C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM ecb_Modules ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000F1C4 File Offset: 0x0000D3C4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM ecb_Modules ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000F270 File Offset: 0x0000D470
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Modules ");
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

		// Token: 0x06000105 RID: 261 RVA: 0x0000F2E4 File Offset: 0x0000D4E4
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
				stringBuilder.Append("order by T.ModuleId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_Modules T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000F3A8 File Offset: 0x0000D5A8
		public string GetMaxModuleId(int ColumnId, string parentModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = parentModuleId;
			array[1].Value = ColumnId;
			stringBuilder.Append("select MAX(ModuleId) FROM ecb_Modules where ColumnId=@ColumnId and ParentModuleId=@ParentModuleId");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			string result;
			if (single == null)
			{
				result = "";
			}
			else
			{
				result = single.ToString();
			}
			return result;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000F444 File Offset: 0x0000D644
		public void MoveUp(int ColumnId, string ModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n                    --向上移动\r\n                    begin transaction\r\n\r\n                    declare @currParentId nvarchar(50),@currModulePath nvarchar(255),@currDepth int,@currOrderId int\r\n                    declare @other_ModulePath nvarchar(255),@newOrderId int,@subChildNum int,@OrderIdDiff int \r\n\r\n                    select @currParentId= ParentModuleId,@currModulePath= ModulePath,@currDepth= ModuleDepth,@currOrderId= SortId \r\n                    from ecb_Modules where ColumnId=@ColumnId AND ModuleId=@ModuleId\r\n\r\n                    select top 1 @newOrderId= SortId,@other_ModulePath= ModulePath\r\n                        from ecb_Modules where ColumnId=@ColumnId AND ParentModuleId=@currParentId and SortId<@currOrderId order by SortId desc\r\n\r\n                    if isnull(@newOrderId,'')<>''\r\n                    begin\r\n\t                    set @OrderIdDiff=@newOrderId-@currOrderId\r\n\t                    select @subChildNum=count(1) from ecb_Modules where ColumnId=@ColumnId AND ModulePath like  @currModulePath +'%'\r\n\r\n\t                    --更新orderId\r\n\t                    update ecb_Modules set SortId = SortId+@OrderIdDiff where ColumnId=@ColumnId AND ModulePath like @currModulePath+'%'\r\n\t                    update ecb_Modules set SortId = SortId+@subChildNum where ColumnId=@ColumnId AND ModulePath like @other_ModulePath+'%'\r\n                    end\r\n\r\n                    if @@ERROR<>0\r\n\t                    rollback transaction\r\n                    else\r\n\t                    commit transaction\r\n\r\n                    GO");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = ColumnId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000F4B8 File Offset: 0x0000D6B8
		public void MoveDown(int ColumnId, string ModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n                    --向下移动\r\n                    begin transaction\r\n\r\n                    declare @currParentId nvarchar(50),@currModulePath nvarchar(255),@currDepth int,@currOrderId int\r\n                    declare @other_ModulePath nvarchar(255),@newOrderId int,@otherSubChildNum int,@OrderIdDiff int \r\n\r\n                    select @currParentId= ParentModuleId,@currModulePath= ModulePath,@currDepth= ModuleDepth,@currOrderId= SortId\r\n                        from ecb_Modules where ColumnId=@ColumnId AND ModuleId=@ModuleId\r\n\r\n                    select top 1 @newOrderId= SortId,@other_ModulePath= ModulePath\r\n                        from ecb_Modules where ColumnId=@ColumnId AND ParentModuleId=@currParentId and SortId>@currOrderId order by SortId \r\n\r\n                    if isnull(@newOrderId,'')<>''\r\n                    begin\r\n\t                    set @OrderIdDiff=@newOrderId-@currOrderId\r\n\t                    select @otherSubChildNum=count(1) from ecb_Modules where ColumnId=@ColumnId AND ModulePath like  @other_ModulePath +'%'\r\n\r\n\t                    --更新orderId\r\n\t                    update ecb_Modules set SortId = SortId+@otherSubChildNum where ColumnId=@ColumnId AND ModulePath like @currModulePath+'%'\r\n\t                    update ecb_Modules set SortId = SortId-@OrderIdDiff where ColumnId=@ColumnId AND ModulePath like @other_ModulePath+'%'\r\n                    end\r\n\r\n                    if @@ERROR<>0\r\n\t                    rollback transaction\r\n                    else\r\n\t                    commit transaction\r\n\r\n                    GO");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ModuleId;
			array[1].Value = ColumnId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000F52C File Offset: 0x0000D72C
		public bool IsHasChild(int ColumnId, string parentModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = parentModuleId;
			array[1].Value = ColumnId;
			stringBuilder.Append("select count(0) FROM ecb_Modules where ColumnId=@ColumnId and ParentModuleId=@ParentModuleId");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}
	}
}
