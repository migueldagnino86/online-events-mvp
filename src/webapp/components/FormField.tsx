type Props = {
  label: string;
  children: React.ReactNode;
  hint?: string;
};

export default function FormField({ label, children, hint }: Props) {
  return (
    <label className="block">
      <div className="text-sm font-medium">{label}</div>
      <div className="mt-1">{children}</div>
      {hint ? <div className="text-xs text-gray-500 mt-1">{hint}</div> : null}
    </label>
  );
}