export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

//الـ <T> معناها إنه الـ items ممكن تكون أي نوع (رحلات، شاحنات...)، فبنعيد استخدامه.