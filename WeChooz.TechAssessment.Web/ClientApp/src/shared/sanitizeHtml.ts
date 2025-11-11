export function sanitizeHtml(input?: string | null): string {
  if (!input) return "";
  const tmp = document.createElement("div");
  tmp.innerHTML = input;
  tmp.querySelectorAll("script, style").forEach((node) => node.remove());

  const allowedTags = new Set(["A", "P", "UL", "OL", "LI", "B", "I", "STRONG", "EM", "BR", "H1", "H2", "H3", "H4"]);
  const allowedAttrs: Record<string, Set<string>> = {
    A: new Set(["href", "title", "target", "rel"]),
  };

  const walker = document.createTreeWalker(tmp, NodeFilter.SHOW_ELEMENT);
  const nodesToRemove: Element[] = [];
  while (walker.nextNode()) {
    const el = walker.currentNode as Element;
    if (!allowedTags.has(el.tagName)) {
      while (el.firstChild) {
        el.parentNode?.insertBefore(el.firstChild, el);
      }
      nodesToRemove.push(el);
      continue;
    }
    Array.from(el.attributes).forEach((attr) => {
      const allowed = allowedAttrs[el.tagName];
      if (!allowed || !allowed.has(attr.name.toLowerCase())) {
        el.removeAttribute(attr.name);
      }
    });
    if (el.tagName === "A") {
      if (!el.getAttribute("target")) el.setAttribute("target", "_blank");
      el.setAttribute("rel", "noopener noreferrer");
    }
  }

  nodesToRemove.forEach((node) => node.remove());
  return tmp.innerHTML;
}
