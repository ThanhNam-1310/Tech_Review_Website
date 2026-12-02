// CompareProductsDialog.jsx
import { useEffect, useMemo, useState } from "react";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { ArrowLeftRight, Layers, Loader2, Search, X } from "lucide-react";
import {
  GetAllProduct,
  GetAllProductOfCategory,
  GetDetailProductById,
} from "@/apis/product.api";

const formatPrice = (price) => {
  if (price == null) return "Liên hệ";
  return new Intl.NumberFormat("vi-VN", {
    style: "currency",
    currency: "VND",
  }).format(price);
};

const formatDate = (dateStr) => {
  if (!dateStr) return "—";
  return new Date(dateStr).toLocaleDateString("vi-VN", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  });
};

const idOf = (p) => p?.id ?? p?.Id ?? p?.productId ?? p?.ProductId;
const thumbOf = (p) =>
  p?.thumbnailUrl ?? p?.thumnailUrl ?? p?.images?.[0] ?? "/placeholder.png";
const specNameOf = (s) => s.label || s.name || s.key || "";

// 2 tone màu: A = sky, B = violet — phân biệt 2 cột so sánh
const TONES = {
  sky: {
    card: "border-sky-200",
    strip: "bg-gradient-to-r from-sky-500 to-teal-400",
    imageBg: "bg-gradient-to-br from-sky-50 via-white to-teal-50",
    badge: "bg-sky-100 text-sky-700 hover:bg-sky-100",
    price:
      "bg-gradient-to-r from-sky-600 to-teal-600 bg-clip-text text-transparent",
  },
  violet: {
    card: "border-violet-200",
    strip: "bg-gradient-to-r from-violet-500 to-fuchsia-400",
    imageBg: "bg-gradient-to-br from-violet-50 via-white to-fuchsia-50",
    badge: "bg-violet-100 text-violet-700 hover:bg-violet-100",
    price:
      "bg-gradient-to-r from-violet-600 to-fuchsia-600 bg-clip-text text-transparent",
  },
};

const ProductHead = ({ product, tone = "sky" }) => {
  const t = TONES[tone];
  return (
    <div
      className={`flex h-full min-w-0 flex-col items-center gap-3 rounded-2xl border ${t.card} bg-card p-6 pt-5 text-center shadow-sm`}
    >
      <div className={`h-1.5 w-full rounded-full ${t.strip}`} />
      <div
        className={`flex aspect-[4/3] w-full max-w-[360px] items-center justify-center overflow-hidden rounded-xl ${t.imageBg}`}
      >
        <img
          src={thumbOf(product)}
          alt={product.name}
          className="h-full w-full object-contain p-3"
        />
      </div>
      {product.brand && (
        <Badge className={`w-fit ${t.badge}`}>{product.brand}</Badge>
      )}
      <h3 className="text-xl font-semibold leading-snug">{product.name}</h3>
      <p className={`mt-auto text-2xl font-bold ${t.price}`}>
        {formatPrice(product.price)}
      </p>
    </div>
  );
};

export default function CompareProductsDialog({
  open,
  onOpenChange,
  productA,
}) {
  // Đối thủ so sánh (bản đầy đủ, đã qua GetDetailProductById)
  const [productB, setProductB] = useState(null);
  const [onlyDiff, setOnlyDiff] = useState(false);

  // Search sản phẩm
  const [keyword, setKeyword] = useState("");
  const [results, setResults] = useState([]);
  const [searching, setSearching] = useState(false);
  const [searched, setSearched] = useState(false);
  const [loadingDetailId, setLoadingDetailId] = useState(null);
  const [error, setError] = useState("");

  // Gợi ý cùng danh mục khi chưa search
  const [suggestions, setSuggestions] = useState([]);
  const [loadingSug, setLoadingSug] = useState(false);

  const categoryId = productA?.categoryId ?? productA?.CategoryId;

  const fetchSuggestions = async () => {
    if (!categoryId) return;
    setLoadingSug(true);
    try {
      const res = await GetAllProductOfCategory(categoryId);
      const data = res.data?.data ?? res.data ?? {};
      const items = data.items ?? (Array.isArray(data) ? data : []);
      // Không cho so sánh sản phẩm với chính nó, lấy tối đa 8 gợi ý
      setSuggestions(
        items.filter((p) => idOf(p) !== idOf(productA)).slice(0, 8),
      );
    } catch {
      setSuggestions([]);
    } finally {
      setLoadingSug(false);
    }
  };

  // Mỗi lần mở dialog thì reset trạng thái chọn/search + tải gợi ý cùng danh mục
  useEffect(() => {
    if (open) {
      setProductB(null);
      setOnlyDiff(false);
      setKeyword("");
      setResults([]);
      setSearched(false);
      setError("");
      setSuggestions([]);
      fetchSuggestions();
    }
  }, [open]);

  const handleSearch = async () => {
    const term = keyword.trim();
    if (!term) {
      setResults([]);
      setSearched(false);
      return;
    }
    setSearching(true);
    setSearched(true);
    setError("");
    try {
      const res = await GetAllProduct({
        search: term,
        pageNumber: 1,
        pageSize: 10,
      });
      const data = res.data ?? {};
      const items = data.items ?? data ?? [];
      // Không cho so sánh sản phẩm với chính nó
      setResults(items.filter((p) => idOf(p) !== idOf(productA)));
    } catch (err) {
      console.error("Lỗi search product:", err);
      setResults([]);
      setError("Tìm kiếm thất bại, thử lại sau.");
    } finally {
      setSearching(false);
    }
  };

  // Chọn 1 kết quả → lấy bản đầy đủ (có specifications) rồi mới so sánh
  const handleSelect = async (item) => {
    const id = idOf(item);
    if (!id) return;
    setLoadingDetailId(id);
    setError("");
    try {
      const res = await GetDetailProductById(id);
      const detail = res.data?.data ?? res.data;
      if (!detail) throw new Error("Không lấy được chi tiết sản phẩm");
      setProductB(detail);
    } catch (err) {
      console.error("Lỗi load product detail:", err);
      setError("Không tải được chi tiết sản phẩm, thử lại sau.");
    } finally {
      setLoadingDetailId(null);
    }
  };

  // Gộp thông tin cơ bản + specifications thành từng dòng so sánh
  const { basicRows, specRows } = useMemo(() => {
    if (!productA || !productB) return { basicRows: [], specRows: [] };

    const withDiff = (r) => ({ ...r, diff: String(r.a) !== String(r.b) });

    const basic = [
      {
        label: "Thương hiệu",
        a: productA.brand || "—",
        b: productB.brand || "—",
      },
      {
        label: "Giá",
        a: formatPrice(productA.price),
        b: formatPrice(productB.price),
      },
      {
        label: "Ngày tạo",
        a: formatDate(productA.createdDate ?? productA.createdAt),
        b: formatDate(productB.createdDate ?? productB.createdAt),
      },
    ].map(withDiff);

    const mapA = new Map(
      (productA.specifications || []).map((s) => [
        specNameOf(s).toLowerCase(),
        { name: specNameOf(s), value: s.value },
      ]),
    );
    const mapB = new Map(
      (productB.specifications || []).map((s) => [
        specNameOf(s).toLowerCase(),
        { name: specNameOf(s), value: s.value },
      ]),
    );

    const keys = [...new Set([...mapA.keys(), ...mapB.keys()])];
    const specs = keys
      .map((k) => ({
        label: mapA.get(k)?.name || mapB.get(k)?.name,
        a: mapA.get(k)?.value ?? "—",
        b: mapB.get(k)?.value ?? "—",
      }))
      .map(withDiff);

    return { basicRows: basic, specRows: specs };
  }, [productA, productB]);

  const visibleBasic = onlyDiff ? basicRows.filter((r) => r.diff) : basicRows;
  const visibleSpecs = onlyDiff ? specRows.filter((r) => r.diff) : specRows;
  const diffCount = [...basicRows, ...specRows].filter((r) => r.diff).length;
  const nothingVisible = visibleBasic.length === 0 && visibleSpecs.length === 0;

  // Chưa search → hiện gợi ý cùng danh mục, đã search → hiện kết quả search
  const shownItems = searched ? results : suggestions;

  const ROW_GRID =
    "grid grid-cols-[120px_minmax(0,1fr)_minmax(0,1fr)] md:grid-cols-[240px_minmax(0,1fr)_minmax(0,1fr)] items-center";

  const renderRow = (row, i) => (
    <div
      key={i}
      className={`${ROW_GRID} px-5 py-3.5 text-[15px] border-t ${
        row.diff
          ? "bg-orange-50 dark:bg-orange-950/30"
          : i % 2 === 1
            ? "bg-muted/30"
            : ""
      }`}
    >
      <span className="text-muted-foreground">{row.label}</span>
      <span
        className={`text-center px-3 break-words ${row.diff ? "font-semibold" : ""}`}
      >
        {row.a}
      </span>
      <span
        className={`text-center px-3 break-words ${row.diff ? "font-semibold" : ""}`}
      >
        {row.b}
      </span>
    </div>
  );

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="w-[97vw] max-w-7xl sm:max-w-7xl max-h-[92vh] overflow-y-auto overflow-x-hidden p-6 md:p-10 rounded-3xl border-sky-100 shadow-xl">
        <DialogHeader>
          <div className="flex items-center gap-3">
            <span className="flex size-11 shrink-0 items-center justify-center rounded-2xl bg-gradient-to-br from-sky-500 to-teal-500 text-white shadow-md shadow-sky-500/25">
              <ArrowLeftRight className="size-5" />
            </span>
            <div>
              <DialogTitle className="text-2xl">So sánh sản phẩm</DialogTitle>
              <DialogDescription>
                Đối chiếu thông tin cơ bản và thông số kỹ thuật giữa 2 sản phẩm.
              </DialogDescription>
            </div>
          </div>
        </DialogHeader>

        {!productA ? (
          <p className="text-sm text-muted-foreground py-10 text-center">
            Chưa có sản phẩm để so sánh.
          </p>
        ) : !productB ? (
          /* ===== Chưa chọn đối thủ: trái = sản phẩm đang xem, phải = search ===== */
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6 md:gap-8 items-start">
            <div className="min-w-0">
              <p className="flex items-center gap-2 text-sm font-semibold mb-3">
                <span className="inline-block h-2 w-2 rounded-full bg-sky-500" />
                Sản phẩm đang xem
              </p>
              <ProductHead product={productA} tone="sky" />
            </div>

            <div className="min-w-0 rounded-2xl border border-sky-100 bg-gradient-to-b from-sky-50/60 to-card p-6 shadow-sm">
              <p className="flex items-center gap-2 text-sm font-semibold mb-3">
                <span className="inline-block h-2 w-2 rounded-full bg-violet-500" />
                Chọn sản phẩm so sánh
              </p>

              <div className="flex gap-2">
                <div className="relative flex-1">
                  <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
                  <Input
                    placeholder="Nhập tên sản phẩm..."
                    value={keyword}
                    onChange={(e) => setKeyword(e.target.value)}
                    onKeyDown={(e) => e.key === "Enter" && handleSearch()}
                    className="pl-9 pr-9 bg-background"
                  />
                  {keyword && (
                    <button
                      type="button"
                      onClick={() => {
                        setKeyword("");
                        setResults([]);
                        setSearched(false);
                      }}
                      className="absolute right-3 top-1/2 -translate-y-1/2 text-muted-foreground hover:text-foreground"
                    >
                      <X className="h-4 w-4" />
                    </button>
                  )}
                </div>
                <Button
                  onClick={handleSearch}
                  disabled={searching}
                  className="bg-gradient-to-r from-sky-500 to-teal-500 hover:from-sky-600 hover:to-teal-600 shadow-sm"
                >
                  {searching ? (
                    <Loader2 className="h-4 w-4 animate-spin" />
                  ) : (
                    "Tìm kiếm"
                  )}
                </Button>
              </div>

              {error && <p className="text-sm text-red-500 mt-3">{error}</p>}

              <div className="mt-4 space-y-2 max-h-[440px] overflow-y-auto pr-1">
                {!searched && !loadingSug && suggestions.length > 0 && (
                  <p className="flex items-center gap-2 pb-1 text-xs font-semibold uppercase tracking-wider text-sky-700">
                    <Layers className="h-3.5 w-3.5" />
                    Cùng danh mục · {suggestions.length} sản phẩm
                  </p>
                )}

                {loadingSug && !searched && (
                  <p className="flex items-center justify-center gap-2 py-6 text-sm text-muted-foreground">
                    <Loader2 className="h-4 w-4 animate-spin" />
                    Đang tải gợi ý...
                  </p>
                )}

                {!searching &&
                  !searched &&
                  !loadingSug &&
                  suggestions.length === 0 && (
                    <p className="text-sm text-muted-foreground py-6 text-center">
                      Nhập tên sản phẩm để tìm đối thủ so sánh.
                    </p>
                  )}

                {!searching && searched && results.length === 0 && !error && (
                  <p className="text-sm text-muted-foreground py-6 text-center">
                    Không tìm thấy sản phẩm nào.
                  </p>
                )}

                {shownItems.map((p) => (
                  <button
                    key={idOf(p)}
                    type="button"
                    onClick={() => handleSelect(p)}
                    disabled={loadingDetailId !== null}
                    className="w-full flex items-center gap-3 rounded-xl border bg-background p-2.5 text-left transition hover:bg-gradient-to-r hover:from-sky-50 hover:to-teal-50/60 hover:border-sky-300 hover:shadow-sm disabled:opacity-60"
                  >
                    <img
                      src={thumbOf(p)}
                      alt=""
                      className="w-14 h-14 rounded-lg border border-sky-100 bg-sky-50 object-cover shrink-0"
                    />
                    <span className="flex-1 min-w-0">
                      <span className="block text-sm font-medium truncate">
                        {p.name ?? p.Name}
                      </span>
                      <span className="block text-xs text-muted-foreground">
                        {p.brand ?? p.Brand ?? ""}
                      </span>
                      <span className="block text-xs font-medium text-sky-700">
                        {formatPrice(p.price ?? p.Price)}
                      </span>
                    </span>
                    {loadingDetailId === idOf(p) && (
                      <Loader2 className="h-4 w-4 animate-spin shrink-0" />
                    )}
                  </button>
                ))}
              </div>
            </div>
          </div>
        ) : (
          /* ===== Đã chọn đủ 2 sản phẩm: bảng so sánh ===== */
          <div className="space-y-6">
            <div className="relative">
              <div className="grid grid-cols-2 gap-4 md:gap-8 items-stretch">
                <ProductHead product={productA} tone="sky" />
                <div className="flex min-w-0 flex-col gap-2">
                  <ProductHead product={productB} tone="violet" />
                </div>
              </div>
              <div className="absolute left-1/2 top-32 hidden -translate-x-1/2 md:flex h-12 w-12 items-center justify-center rounded-full bg-gradient-to-br from-sky-500 to-violet-500 text-sm font-bold text-white shadow-md ring-4 ring-background">
                VS
              </div>
              <div className="mt-4 text-center">
                <Button
                  type="button"
                  variant="outline"
                  size="sm"
                  onClick={() => setProductB(null)}
                >
                  <X className="mr-1 h-3 w-3" />
                  Đổi sản phẩm so sánh
                </Button>
              </div>
            </div>

            <div className="flex flex-wrap items-center justify-between gap-2 rounded-xl bg-muted/50 px-4 py-3">
              <p className="text-sm text-muted-foreground">
                Có{" "}
                <span className="font-semibold text-foreground">
                  {diffCount}
                </span>{" "}
                điểm khác nhau
                <span className="ml-2 inline-block h-3 w-3 rounded-sm bg-orange-100 border border-orange-200 align-middle" />{" "}
                = dòng khác nhau
              </p>
              <label className="flex items-center gap-2 text-sm cursor-pointer select-none">
                <input
                  type="checkbox"
                  checked={onlyDiff}
                  onChange={(e) => setOnlyDiff(e.target.checked)}
                  className="h-4 w-4 accent-orange-600"
                />
                Chỉ hiện điểm khác nhau
              </label>
            </div>

            <div className="rounded-2xl border overflow-hidden shadow-sm">
              <div
                className={`${ROW_GRID} bg-gradient-to-r from-sky-50 via-sky-50/60 to-violet-50 px-5 py-3.5 text-[15px] font-semibold sticky top-0 z-10`}
              >
                <span>Tiêu chí</span>
                <span className="text-center truncate px-3 text-sky-700">
                  {productA.name}
                </span>
                <span className="text-center truncate px-3 text-violet-700">
                  {productB.name}
                </span>
              </div>

              {nothingVisible ? (
                <p className="text-sm text-muted-foreground py-8 text-center">
                  2 sản phẩm giống hệt nhau ở mọi tiêu chí.
                </p>
              ) : (
                <>
                  {visibleBasic.map(renderRow)}

                  {(visibleSpecs.length > 0 || !onlyDiff) && (
                    <div className="border-t bg-muted/40 px-5 py-2.5 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                      Thông số kỹ thuật
                    </div>
                  )}
                  {visibleSpecs.length > 0
                    ? visibleSpecs.map(renderRow)
                    : !onlyDiff && (
                        <p className="border-t px-5 py-4 text-center text-sm text-muted-foreground">
                          Chưa có thông số kỹ thuật để so sánh.
                        </p>
                      )}
                </>
              )}
            </div>
          </div>
        )}
      </DialogContent>
    </Dialog>
  );
}
