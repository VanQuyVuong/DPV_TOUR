export interface AdminTourItem {
  id: string;
  code: string;
  name: string;
  shortDescription?: string | null;
  days: number;
  nights: number;
  adultPrice: number;
  tourTypeName?: string | null;
  departmentId: string;
  status: string;
  openDepartureCount: number;
  coverImageUrl?: string | null;
}

export interface AdminToursPage {
  items: AdminTourItem[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
