export interface IParamsPage {
    pageSize: number,
    currentPage: number,
    rowCount: number,
    pageCount: number,
    firstRowOnPage: number,
    lastRowOnPage: number  
}

export interface IPageResult<T> extends IParamsPage {
    results: T[];
}

export const setParamsPageAdapter = (params: IParamsPage) => ({
    pageSize: params.pageSize,
    currentPage: params.currentPage,
    rowCount: params.rowCount,
    pageCount: params.pageCount,
    firstRowOnPage: params.firstRowOnPage,
    lastRowOnPage: params.lastRowOnPage
});


export const setPageAdapter = (page: number, pageSize: number = 10):string => (`page=${page}&pageSize=${pageSize}`);