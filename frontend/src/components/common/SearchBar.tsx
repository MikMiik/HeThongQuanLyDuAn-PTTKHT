"use client";

import { useEffect, useState } from "react";
import { usePathname, useRouter, useSearchParams } from "next/navigation";
import { Search } from "lucide-react";
import { Input } from "@/components/ui/input";
import { useDebounce } from "@/hooks/useDebounce";
import { cn } from "@/lib/utils";

interface SearchBarProps {
  paramName?: string;
  placeholder?: string;
  className?: string;
  containerClassName?: string;
}

export default function SearchBar({
  paramName = "search",
  placeholder = "Tìm kiếm...",
  className,
  containerClassName,
}: SearchBarProps) {
  const router = useRouter();
  const pathname = usePathname();
  const searchParams = useSearchParams();
  const [query, setQuery] = useState(searchParams.get(paramName) ?? "");
  const debouncedQuery = useDebounce(query, 300);

  useEffect(() => {
    const current = searchParams.get(paramName) ?? "";
    if (debouncedQuery === current) return;

    const params = new URLSearchParams(searchParams.toString());
    if (debouncedQuery) {
      params.set(paramName, debouncedQuery);
    } else {
      params.delete(paramName);
    }

    const qs = params.toString();
    router.replace(qs ? `${pathname}?${qs}` : pathname, { scroll: false });
  }, [debouncedQuery, router, pathname, searchParams, paramName]);

  return (
    <div className={cn("relative", containerClassName)}>
      <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" />
      <Input
        type="text"
        placeholder={placeholder}
        value={query}
        onChange={(event) => setQuery(event.target.value)}
        className={cn("pl-9", className)}
      />
    </div>
  );
}
