import { ManagerDepartureDetailView } from "@/features/manager/components/ManagerDepartureDetailView";

export default async function ManagerDepartureDetailPage({
  params,
}: {
  params: Promise<{ departureId: string }>;
}) {
  const { departureId } = await params;
  return <ManagerDepartureDetailView departureId={departureId} />;
}
