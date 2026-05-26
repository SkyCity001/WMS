import request from './request'

export const warehouseApi = {
  getAll: () => request.post('/warehouse/getAll'),
  getPage: (data: any) => request.post('/warehouse/getPage', data),
  getById: (id: string) => request.post('/warehouse/getById', { id }),
  create: (data: any) => request.post('/warehouse/create', data),
  update: (data: any) => request.post('/warehouse/update', data),
  delete: (id: string) => request.post('/warehouse/delete', { id })
}

export const merchantApi = {
  getAll: () => request.post('/merchant/getAll'),
  getPage: (data: any) => request.post('/merchant/getPage', data),
  getById: (id: string) => request.post('/merchant/getById', { id }),
  create: (data: any) => request.post('/merchant/create', data),
  update: (data: any) => request.post('/merchant/update', data),
  delete: (id: string) => request.post('/merchant/delete', { id })
}

export const goodsApi = {
  getAll: () => request.post('/goods/getAll'),
  getPage: (data: any) => request.post('/goods/getPage', data),
  getById: (id: string) => request.post('/goods/getById', { id }),
  create: (data: any) => request.post('/goods/create', data),
  update: (data: any) => request.post('/goods/update', data),
  delete: (id: string) => request.post('/goods/delete', { id })
}

export const inventoryApi = {
  getAll: () => request.post('/inventory/getAll'),
  getPage: (data: any) => request.post('/inventory/getPage', data),
  getById: (id: string) => request.post('/inventory/getById', { id }),
  create: (data: any) => request.post('/inventory/create', data),
  update: (data: any) => request.post('/inventory/update', data),
  delete: (id: string) => request.post('/inventory/delete', { id })
}

export const inStockApi = {
  getAll: () => request.post('/instockorder/getAll'),
  getPage: (data: any) => request.post('/instockorder/getPage', data),
  getById: (id: string) => request.post('/instockorder/getById', { id }),
  getByType: (type: string) => request.post('/instockorder/getByType', { type }),
  create: (data: any) => request.post('/instockorder/create', data),
  update: (data: any) => request.post('/instockorder/update', data),
  delete: (id: string) => request.post('/instockorder/delete', { id }),
  updateStatus: (data: any) => request.post('/instockorder/updateStatus', data),
  createDetail: (data: any) => request.post('/instockorderdetail/create', data)
}

export const outStockApi = {
  getAll: () => request.post('/outstockorder/getAll'),
  getPage: (data: any) => request.post('/outstockorder/getPage', data),
  getById: (id: string) => request.post('/outstockorder/getById', { id }),
  getByType: (type: string) => request.post('/outstockorder/getByType', { type }),
  create: (data: any) => request.post('/outstockorder/create', data),
  update: (data: any) => request.post('/outstockorder/update', data),
  delete: (id: string) => request.post('/outstockorder/delete', { id }),
  updateStatus: (data: any) => request.post('/outstockorder/updateStatus', data),
  createDetail: (data: any) => request.post('/outstockorderdetail/create', data)
}

export const userApi = {
  login: (data: any) => request.post('/user/login', data),
  getAll: () => request.post('/user/getAll'),
  getPage: (data: any) => request.post('/user/getPage', data),
  getById: (id: string) => request.post('/user/getById', { id }),
  create: (data: any) => request.post('/user/create', data),
  update: (data: any) => request.post('/user/update', data),
  delete: (id: string) => request.post('/user/delete', { id }),
  getPermissions: () => request.post('/user/getPermissions')
}

export const dictionaryApi = {
  getAll: () => request.post('/dictionary/getAll'),
  getPage: (data: any) => request.post('/dictionary/getPage', data),
  getById: (id: string) => request.post('/dictionary/getById', { id }),
  getByType: (type: string) => request.post('/dictionary/getByType', { type }),
  create: (data: any) => request.post('/dictionary/create', data),
  update: (data: any) => request.post('/dictionary/update', data),
  delete: (id: string) => request.post('/dictionary/delete', { id })
}

export const permissionApi = {
  getAll: () => request.post('/permission/getAll'),
  getPage: (data: any) => request.post('/permission/getPage', data),
  getById: (id: string) => request.post('/permission/getById', { id }),
  getByType: (type: string) => request.post('/permission/getByType', { type }),
  create: (data: any) => request.post('/permission/create', data),
  update: (data: any) => request.post('/permission/update', data),
  delete: (id: string) => request.post('/permission/delete', { id })
}

export const roleApi = {
  getAll: () => request.post('/role/getAll'),
  getPage: (data: any) => request.post('/role/getPage', data),
  getById: (id: string) => request.post('/role/getById', { id }),
  getByCode: (code: string) => request.post('/role/getByCode', { code }),
  create: (data: any) => request.post('/role/create', data),
  update: (data: any) => request.post('/role/update', data),
  delete: (id: string) => request.post('/role/delete', { id }),
  getPermissions: (id: string) => request.post('/role/getPermissions', { roleId: id }),
  assignPermissions: (data: any) => request.post('/role/assignPermissions', data)
}

// 商城API
export const shopUserApi = {
  getAll: () => request.post('/shopuser/getAll'),
  getPage: (data: any) => request.post('/shopuser/getPage', data),
  getById: (id: string) => request.post('/shopuser/getById', { id }),
  create: (data: any) => request.post('/shopuser/create', data),
  update: (data: any) => request.post('/shopuser/update', data),
  delete: (id: string) => request.post('/shopuser/delete', { id })
}

export const shopGoodsApi = {
  getAll: () => request.post('/shopgoods/getAll'),
  getAllWithCategory: () => request.post('/shopgoods/getAllWithCategory'),
  getPage: (data: any) => request.post('/shopgoods/getPage', data),
  getById: (id: string) => request.post('/shopgoods/getById', { id }),
  create: (data: any) => request.post('/shopgoods/create', data),
  update: (data: any) => request.post('/shopgoods/update', data),
  delete: (id: string) => request.post('/shopgoods/delete', { id })
}

export const shopGoodsCategoryApi = {
  getAll: () => request.post('/shopgoodscategory/getAll'),
  getTree: () => request.post('/shopgoodscategory/getTree'),
  getPage: (data: any) => request.post('/shopgoodscategory/getPage', data),
  getById: (id: string) => request.post('/shopgoodscategory/getById', { id }),
  create: (data: any) => request.post('/shopgoodscategory/create', data),
  update: (data: any) => request.post('/shopgoodscategory/update', data),
  delete: (id: string) => request.post('/shopgoodscategory/delete', { id })
}

export const shopCartApi = {
  getAll: () => request.post('/shopcart/getAll'),
  getPage: (data: any) => request.post('/shopcart/getPage', data),
  getById: (id: string) => request.post('/shopcart/getById', { id }),
  create: (data: any) => request.post('/shopcart/create', data),
  update: (data: any) => request.post('/shopcart/update', data),
  delete: (id: string) => request.post('/shopcart/delete', { id })
}

export const shopOrderApi = {
  getAll: () => request.post('/shoporder/getAll'),
  getPage: (data: any) => request.post('/shoporder/getPage', data),
  getById: (id: string) => request.post('/shoporder/getById', { id }),
  create: (data: any) => request.post('/shoporder/create', data),
  update: (data: any) => request.post('/shoporder/update', data),
  delete: (id: string) => request.post('/shoporder/delete', { id })
}

export const shopCouponApi = {
  getAll: () => request.post('/shopcoupon/getAll'),
  getPage: (data: any) => request.post('/shopcoupon/getPage', data),
  getById: (id: string) => request.post('/shopcoupon/getById', { id }),
  create: (data: any) => request.post('/shopcoupon/create', data),
  update: (data: any) => request.post('/shopcoupon/update', data),
  delete: (id: string) => request.post('/shopcoupon/delete', { id })
}

export const shopReviewApi = {
  getAll: () => request.post('/shopreview/getAll'),
  getPage: (data: any) => request.post('/shopreview/getPage', data),
  getById: (id: string) => request.post('/shopreview/getById', { id }),
  create: (data: any) => request.post('/shopreview/create', data),
  update: (data: any) => request.post('/shopreview/update', data),
  delete: (id: string) => request.post('/shopreview/delete', { id })
}

export const shopFavoriteApi = {
  getAll: () => request.post('/shopfavorite/getAll'),
  getPage: (data: any) => request.post('/shopfavorite/getPage', data),
  getById: (id: string) => request.post('/shopfavorite/getById', { id }),
  create: (data: any) => request.post('/shopfavorite/create', data),
  update: (data: any) => request.post('/shopfavorite/update', data),
  delete: (id: string) => request.post('/shopfavorite/delete', { id })
}

export const shopPaymentApi = {
  getAll: () => request.post('/shoppayment/getAll'),
  getPage: (data: any) => request.post('/shoppayment/getPage', data),
  getById: (id: string) => request.post('/shoppayment/getById', { id }),
  create: (data: any) => request.post('/shoppayment/create', data),
  update: (data: any) => request.post('/shoppayment/update', data),
  delete: (id: string) => request.post('/shoppayment/delete', { id })
}

// 商户库存API
export const merchantStockApi = {
  getAll: () => request.post('/merchantstock/getAll'),
  getPage: (data: any) => request.post('/merchantstock/getPage', data),
  getById: (id: string) => request.post('/merchantstock/getById', { id }),
  create: (data: any) => request.post('/merchantstock/create', data),
  update: (data: any) => request.post('/merchantstock/update', data),
  delete: (id: string) => request.post('/merchantstock/delete', { id })
}

// 商户发货API
export const merchantDeliveryApi = {
  getAll: () => request.post('/merchantdeliveryorder/getAll'),
  getPage: (data: any) => request.post('/merchantdeliveryorder/getPage', data),
  getById: (id: string) => request.post('/merchantdeliveryorder/getById', { id }),
  create: (data: any) => request.post('/merchantdeliveryorder/create', data),
  update: (data: any) => request.post('/merchantdeliveryorder/update', data),
  delete: (id: string) => request.post('/merchantdeliveryorder/delete', { id }),
  doDelivery: (data: any) => request.post('/merchantdeliveryorder/doDelivery', data),
  confirmReceive: (id: string) => request.post('/merchantdeliveryorder/confirmReceive', { orderId: id }),
  cancel: (data: any) => request.post('/merchantdeliveryorder/cancel', data)
}

// 文件上传API
export const uploadApi = {
  image: (file: File) => {
    const formData = new FormData()
    formData.append('file', file)
    return axios.post('http://localhost:5002/api/upload/image', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    })
  }
}