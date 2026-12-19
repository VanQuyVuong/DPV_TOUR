import { ManagerTourDetailView } from "@/features/manager/components/ManagerTourDetailView";

export default async function ManagerTourDetailPage({
  params,
}: {
  params: Promise<{ tourId: string }>;
}) {
  const { tourId } = await params;
  return <ManagerTourDetailView tourId={tourId} />;
}
