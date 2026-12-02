import React from "react";
import { Link } from "react-router-dom";
import { Eye, Heart, Lock, Star, BadgeCheck } from "lucide-react";
//import { getCategoryStyle } from "./categoryColors";
import { getCategoryStyle } from "@/utils/constants/categoryColors";

const formatDate = (iso) => {
  if (!iso) return "";
  const d = new Date(iso);
  return isNaN(d) ? "" : d.toLocaleDateString("vi-VN");
};

const PostBadges = ({ post }) => {
  if (!post.isHightLight && !post.isPrivate && !post.isEditorPick) return null;
  return (
    <div className="flex flex-wrap gap-1.5">
      {post.isHightLight && (
        <span className="inline-flex items-center gap-1 rounded-full bg-teal-500 px-2 py-0.5 text-[11px] font-semibold text-white">
          <Star className="h-3 w-3 fill-white" />
          Nổi bật
        </span>
      )}
      {post.isEditorPick && (
        <span className="inline-flex items-center gap-1 rounded-full bg-violet-600 px-2 py-0.5 text-[11px] font-semibold text-white">
          <BadgeCheck className="h-3 w-3" />
          Chuyên gia bình chọn
        </span>
      )}
      {post.isPrivate && (
        <span className="inline-flex items-center gap-1 rounded-full bg-zinc-700 px-2 py-0.5 text-[11px] font-semibold text-white">
          <Lock className="h-3 w-3" />
          Riêng tư
        </span>
      )}
    </div>
  );
};

const PostMeta = ({ post, className = "" }) => (
  <p
    className={`flex flex-wrap items-center gap-x-3 gap-y-1 text-slate-500 ${className}`}
  >
    {post.authorName && (
      <span className="font-medium text-slate-700">{post.authorName}</span>
    )}
    {post.publicDate && <span>{formatDate(post.publicDate)}</span>}
    <span className="inline-flex items-center gap-1">
      <Eye className="h-3.5 w-3.5 text-sky-500" />
      {post.viewCount ?? 0}
    </span>
    <span className="inline-flex items-center gap-1">
      <Heart className="h-3.5 w-3.5 text-rose-500" />
      {post.likeCount ?? 0}
    </span>
  </p>
);

export default function PostCard({ post, variant = "row" }) {
  if (!post) return null;
  const href = `/post/${post.id}`;
  const cat = getCategoryStyle(
    post.categoryId ?? post.categoryName ?? post.category,
  );

  // ===== Card lớn (bài hero ở giữa mục Nổi bật hôm nay) =====
  if (variant === "featured") {
    return (
      <Link
        to={href}
        className={`group block rounded-2xl border ${cat.bg} ${cat.border} p-4 shadow-sm transition-shadow hover:shadow-md`}
      >
        <div className="relative overflow-hidden rounded-xl border border-sky-100">
          {post.thumbnailUrl ? (
            <img
              src={post.thumbnailUrl}
              alt={post.title}
              className="aspect-[16/9] w-full object-cover transition-transform duration-300 group-hover:scale-105"
            />
          ) : (
            <div className="aspect-[16/9] w-full bg-sky-50" />
          )}
          <div className="absolute left-3 top-3">
            <PostBadges post={post} />
          </div>
        </div>
        <h3 className="mt-3 text-xl font-bold leading-snug transition-colors group-hover:text-sky-600 line-clamp-2 md:text-2xl">
          {post.title}
        </h3>
        <PostMeta post={post} className="mt-2 text-sm" />
      </Link>
    );
  }

  // ===== Card dọc (dùng cho lưới bài viết nếu cần) =====
  if (variant === "card") {
    return (
      <Link
        to={href}
        className={`group block rounded-2xl border ${cat.bg} ${cat.border} p-3 shadow-sm transition-shadow hover:shadow-md`}
      >
        <div className="relative overflow-hidden rounded-xl border border-sky-100">
          {post.thumbnailUrl ? (
            <img
              src={post.thumbnailUrl}
              alt={post.title}
              className="aspect-video w-full object-cover transition-transform duration-300 group-hover:scale-105"
            />
          ) : (
            <div className="aspect-video w-full bg-sky-50" />
          )}
          <div className="absolute left-3 top-3">
            <PostBadges post={post} />
          </div>
        </div>
        <h3 className="mt-3 font-semibold leading-snug transition-colors group-hover:text-sky-600 line-clamp-2">
          {post.title}
        </h3>
        <PostMeta post={post} className="mt-1.5 text-xs" />
      </Link>
    );
  }

  // ===== Dạng hàng ngang (list theo chủ đề) =====
  return (
    <Link
      to={href}
      className={`group flex gap-4 rounded-xl border ${cat.bg} ${cat.border} px-4 py-4 shadow-sm transition-shadow hover:shadow-md`}
    >
      {post.thumbnailUrl ? (
        <img
          src={post.thumbnailUrl}
          alt={post.title}
          className="aspect-[4/3] w-36 shrink-0 rounded-lg border border-sky-100 object-cover md:w-44"
        />
      ) : (
        <div className="aspect-[4/3] w-36 shrink-0 rounded-lg border border-sky-100 bg-sky-50 md:w-44" />
      )}
      <div className="min-w-0 flex-1">
        <PostBadges post={post} />
        <h3 className="mt-1 font-semibold leading-snug transition-colors group-hover:text-sky-600 line-clamp-2">
          {post.title}
        </h3>
        <PostMeta post={post} className="mt-1.5 text-xs" />
      </div>
    </Link>
  );
}
